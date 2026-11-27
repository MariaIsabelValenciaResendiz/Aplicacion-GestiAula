using System.Data.Common;
using GestiAula.Application.Common.Interfaces;
using GestiAula.Application.Features.ListarAlumnosPorGrupo;
using GestiAula.Application.Features.RegistrarAlumno;
using GestiAula.Application.Features.RestablecerContrasenaTutor;
using GestiAula.Domain.Entities;
using GestiAula.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GestiAula.Infrastructure.Repositories;

/// <summary>
/// Implementación (con Entity Framework) del contrato IAlumnoRepository.
/// Antes usaba Dapper con SQL escrito a mano; ahora EF arma las consultas con parámetros.
/// </summary>
public class AlumnoRepository : IAlumnoRepository
{
    // Nombre del candado de MySQL que evita que dos inscripciones al mismo tiempo
    // reciban el mismo expediente.
    private const string NombreCandado = "gestiaula_expediente";

    private readonly GestiAulaDbContext _db;

    // El DbContext lo entrega .NET (inyección de dependencias).
    public AlumnoRepository(GestiAulaDbContext db)
    {
        _db = db;
    }

    public Task<bool> ExistePorCurpAsync(string curp, CancellationToken ct) =>
        _db.Alumnos.AnyAsync(a => a.Curp == curp, ct);

    public async Task<IReadOnlyList<AlumnoListaDto>> ListarPorGrupoAsync(int idGrupo, CancellationToken ct)
    {
        // Orden alfabético de apellidos y luego nombre.
        var alumnos = await _db.Alumnos
            .AsNoTracking()
            .Where(a => a.IdGrupo == idGrupo)
            .OrderBy(a => a.Apellido1)
            .ThenBy(a => a.Apellido2)
            .ThenBy(a => a.Nombre)
            .Select(a => new AlumnoListaDto
            {
                IdAlumno = a.IdAlumno,
                Nombre = a.Nombre,
                Apellido1 = a.Apellido1
            })
            .ToListAsync(ct);

        // El número de lista NO se guarda en la base: es la posición en el orden alfabético.
        // Por eso cambia solo cuando entra un alumno con un apellido anterior.
        for (var i = 0; i < alumnos.Count; i++)
            alumnos[i].NumeroLista = i + 1;

        return alumnos;
    }

    public Task<AlumnoCuenta?> ObtenerCuentaAsync(int idAlumno, CancellationToken ct) =>
        _db.Alumnos
            .AsNoTracking()
            .Where(a => a.IdAlumno == idAlumno)
            .Select(a => new AlumnoCuenta(a.IdGrupo, a.Expediente))
            .FirstOrDefaultAsync(ct);

    // Un solo UPDATE directo a la base: solo cambia el hash de esa cuenta.
    public Task<int> ActualizarPasswordTutorAsync(int idAlumno, string passwordHash, CancellationToken ct) =>
        _db.CuentasTutor
            .Where(c => c.IdAlumno == idAlumno)
            .ExecuteUpdateAsync(s => s.SetProperty(c => c.PasswordHash, passwordHash), ct);

    public async Task<ResultadoInscripcion> InscribirAsync(NuevaInscripcion datos, CancellationToken ct)
    {
        // El candado de MySQL pertenece a UNA conexión: se abre la conexión a mano
        // para que el candado y la transacción usen la misma.
        await _db.Database.OpenConnectionAsync(ct);
        try
        {
            // Si otra inscripción tiene el candado, esta espera hasta 10 segundos.
            // Así el cálculo del consecutivo y el guardado ocurren de uno en uno.
            if (!await AdquirirCandadoAsync(ct))
                throw new InvalidOperationException("El sistema está ocupado registrando otro alumno. Intenta de nuevo.");

            try
            {
                // Transacción: todo se guarda o nada se guarda. Si ocurre un error antes de
                // Commit, al salir del bloque MySQL deshace todo (rollback automático).
                await using var transaccion = await _db.Database.BeginTransactionAsync(ct);

                // 1. Expediente = año + consecutivo de 4 dígitos (por ejemplo 20260001).
                //    Como siempre tiene el mismo largo, el último del año es el mayor en orden de texto.
                var anio = DateTime.Now.Year;
                var prefijo = anio.ToString();
                var ultimo = await _db.Alumnos
                    .Where(a => a.Expediente.StartsWith(prefijo))
                    .OrderByDescending(a => a.Expediente)
                    .Select(a => a.Expediente)
                    .FirstOrDefaultAsync(ct);
                var consecutivo = ultimo is null ? 0 : int.Parse(ultimo.Substring(4));
                var expediente = $"{anio}{consecutivo + 1:D4}";

                // 2. Tutor: si ya existe uno con ese CURP se reutiliza (un tutor puede tener
                //    varios hijos); si no, se crea.
                var tutor = await _db.Tutores.FirstOrDefaultAsync(t => t.Curp == datos.TutorCurp, ct);
                if (tutor is null)
                {
                    tutor = new Tutor
                    {
                        Nombre = datos.TutorNombre,
                        Apellido1 = datos.TutorApellido1,
                        Apellido2 = datos.TutorApellido2,
                        Curp = datos.TutorCurp,
                        Telefono1 = datos.TutorTelefono1,
                        Telefono2 = datos.TutorTelefono2,
                        Direccion = datos.TutorDireccion
                    };
                    _db.Tutores.Add(tutor);
                    await _db.SaveChangesAsync(ct);   // aquí MySQL le asigna su IdTutor
                }

                // 3. Alumno, con el expediente generado y el id del tutor.
                var alumno = new Alumno
                {
                    Expediente = expediente,
                    Nombre = datos.Nombre,
                    Apellido1 = datos.Apellido1,
                    Apellido2 = datos.Apellido2,
                    Curp = datos.Curp,
                    Direccion = datos.Direccion,
                    FechaNacimiento = datos.FechaNacimiento,
                    IdGrupo = datos.IdGrupo,
                    IdTutor = tutor.IdTutor
                };
                _db.Alumnos.Add(alumno);
                await _db.SaveChangesAsync(ct);       // aquí MySQL le asigna su IdAlumno

                // 4. Cuenta del tutor: solo se guarda el hash de la contraseña.
                //    El usuario del tutor es el expediente del alumno.
                _db.CuentasTutor.Add(new CuentaTutor
                {
                    IdAlumno = alumno.IdAlumno,
                    PasswordHash = datos.PasswordHash
                });
                await _db.SaveChangesAsync(ct);

                // Todo salió bien: se confirma.
                await transaccion.CommitAsync(ct);

                return new ResultadoInscripcion(alumno.IdAlumno, expediente);
            }
            finally
            {
                // Se libera el candado siempre, haya salido bien o mal.
                await LiberarCandadoAsync();
            }
        }
        finally
        {
            await _db.Database.CloseConnectionAsync();
        }
    }

    // Pide el candado de MySQL (espera hasta 10 segundos). Devuelve true si lo obtuvo.
    private async Task<bool> AdquirirCandadoAsync(CancellationToken ct)
    {
        using var comando = _db.Database.GetDbConnection().CreateCommand();
        comando.CommandText = "SELECT GET_LOCK(@nombre, 10)";
        AgregarParametro(comando, "@nombre", NombreCandado);

        var resultado = await comando.ExecuteScalarAsync(ct);
        return resultado is not null && resultado is not DBNull && Convert.ToInt32(resultado) == 1;
    }

    // Libera el candado de MySQL.
    private async Task LiberarCandadoAsync()
    {
        using var comando = _db.Database.GetDbConnection().CreateCommand();
        comando.CommandText = "SELECT RELEASE_LOCK(@nombre)";
        AgregarParametro(comando, "@nombre", NombreCandado);
        await comando.ExecuteScalarAsync();
    }

    // Agrega un parámetro al comando (nunca se pega el texto dentro del SQL).
    private static void AgregarParametro(DbCommand comando, string nombre, object valor)
    {
        var parametro = comando.CreateParameter();
        parametro.ParameterName = nombre;
        parametro.Value = valor;
        comando.Parameters.Add(parametro);
    }
}
