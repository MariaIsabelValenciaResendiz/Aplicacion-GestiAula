using Dapper;
using GestiAula.Application.Common.Interfaces;
using GestiAula.Application.Features.ListarAlumnosPorGrupo;
using GestiAula.Application.Features.RegistrarAlumno;

namespace GestiAula.Infrastructure.Repositories;

/// <summary>
/// Implementación (con Dapper y MySQL) del contrato IAlumnoRepository.
/// </summary>
public class AlumnoRepository : IAlumnoRepository
{
    // Nombre del candado de MySQL que evita que dos inscripciones al mismo tiempo
    // reciban el mismo expediente.
    private const string NombreCandado = "gestiaula_expediente";

    private readonly IDbConnectionFactory _connectionFactory;

    public AlumnoRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<bool> ExistePorCurpAsync(string curp, CancellationToken ct)
    {
        const string sql = "SELECT COUNT(1) FROM alumno WHERE curp = @curp";

        using var connection = _connectionFactory.CreateConnection();
        connection.Open();

        var total = await connection.ExecuteScalarAsync<int>(
            new CommandDefinition(sql, new { curp }, cancellationToken: ct));

        return total > 0;
    }

    public async Task<IReadOnlyList<AlumnoListaDto>> ListarPorGrupoAsync(int idGrupo, CancellationToken ct)
    {
        // MySQL entrega los alumnos en orden alfabético de apellidos.
        const string sql = @"SELECT idAlumno AS IdAlumno, nombre AS Nombre, apellido1 AS Apellido1
                             FROM alumno
                             WHERE idGrupo2 = @idGrupo
                             ORDER BY apellido1, apellido2, nombre";

        using var connection = _connectionFactory.CreateConnection();
        connection.Open();

        var alumnos = (await connection.QueryAsync<AlumnoListaDto>(
            new CommandDefinition(sql, new { idGrupo }, cancellationToken: ct))).ToList();

        // El número de lista NO se guarda en la base: es la posición en el orden alfabético.
        // Por eso cambia solo cuando entra un alumno con un apellido anterior.
        for (var i = 0; i < alumnos.Count; i++)
            alumnos[i].NumeroLista = i + 1;

        return alumnos;
    }

    public async Task<ResultadoInscripcion> InscribirAsync(NuevaInscripcion datos, CancellationToken ct)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();

        // Candado con nombre: si otra inscripción lo tiene, esta espera hasta 10 segundos.
        // Así el cálculo del consecutivo y el guardado ocurren de uno en uno.
        var candado = await connection.ExecuteScalarAsync<int?>(
            new CommandDefinition("SELECT GET_LOCK(@nombre, 10)", new { nombre = NombreCandado }, cancellationToken: ct));

        if (candado != 1)
            throw new InvalidOperationException("El sistema está ocupado registrando otro alumno. Intenta de nuevo.");

        try
        {
            // Transacción: todo se guarda o nada se guarda. Si ocurre un error antes de
            // Commit, al salir del bloque MySQL deshace todo (rollback automático).
            using var transaction = connection.BeginTransaction();

            // 1. Expediente = año + consecutivo de 4 dígitos (por ejemplo 20260001).
            //    El consecutivo es el mayor ya usado en el año, más uno.
            var anio = DateTime.Now.Year;
            var maximo = await connection.ExecuteScalarAsync<int>(new CommandDefinition(
                @"SELECT COALESCE(MAX(CAST(SUBSTRING(expediente, 5) AS UNSIGNED)), 0)
                  FROM alumno
                  WHERE expediente LIKE @prefijo",
                new { prefijo = $"{anio}%" },
                transaction: transaction,
                cancellationToken: ct));
            var expediente = $"{anio}{maximo + 1:D4}";

            // 2. Tutor: si ya existe uno con ese CURP se reutiliza (un tutor puede tener
            //    varios hijos); si no, se crea.
            var idTutor = await connection.ExecuteScalarAsync<int?>(new CommandDefinition(
                "SELECT idTutor FROM tutor WHERE curp = @curp LIMIT 1",
                new { curp = datos.TutorCurp },
                transaction: transaction,
                cancellationToken: ct));

            if (idTutor is null)
            {
                idTutor = await connection.ExecuteScalarAsync<int>(new CommandDefinition(
                    @"INSERT INTO tutor (nombre, apellidoT1, apellidoT2, curp, tel1, tel2, direccion)
                      VALUES (@TutorNombre, @TutorApellido1, @TutorApellido2, @TutorCurp,
                              @TutorTelefono1, @TutorTelefono2, @TutorDireccion);
                      SELECT LAST_INSERT_ID();",
                    datos,
                    transaction: transaction,
                    cancellationToken: ct));
            }

            // 3. Alumno, con el expediente generado y el id del tutor.
            var idAlumno = await connection.ExecuteScalarAsync<int>(new CommandDefinition(
                @"INSERT INTO alumno (expediente, nombre, apellido1, apellido2, curp,
                                      direccion, fec_nac, idGrupo2, idTutor2)
                  VALUES (@expediente, @Nombre, @Apellido1, @Apellido2, @Curp,
                          @Direccion, @FechaNacimiento, @IdGrupo, @idTutor);
                  SELECT LAST_INSERT_ID();",
                new
                {
                    expediente,
                    datos.Nombre,
                    datos.Apellido1,
                    datos.Apellido2,
                    datos.Curp,
                    datos.Direccion,
                    datos.FechaNacimiento,
                    datos.IdGrupo,
                    idTutor
                },
                transaction: transaction,
                cancellationToken: ct));

            // 4. Cuenta del tutor: solo se guarda el hash de la contraseña.
            //    El usuario del tutor es el expediente del alumno.
            await connection.ExecuteAsync(new CommandDefinition(
                "INSERT INTO cuenta_tutor (idAlumno5, `contraseña`) VALUES (@idAlumno, @PasswordHash)",
                new { idAlumno, datos.PasswordHash },
                transaction: transaction,
                cancellationToken: ct));

            // Todo salió bien: se confirma.
            transaction.Commit();

            return new ResultadoInscripcion(idAlumno, expediente);
        }
        finally
        {
            // Se libera el candado siempre, haya salido bien o mal.
            await connection.ExecuteScalarAsync<int?>(
                new CommandDefinition("SELECT RELEASE_LOCK(@nombre)", new { nombre = NombreCandado }));
        }
    }
}