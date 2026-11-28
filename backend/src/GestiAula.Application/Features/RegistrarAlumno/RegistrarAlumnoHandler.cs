using System.Security.Cryptography;
using GestiAula.Application.Common.Interfaces;
using GestiAula.Domain.Exceptions;
using MediatR;

namespace GestiAula.Application.Features.RegistrarAlumno;

/// <summary>
/// Handler: ejecuta el caso de uso "registrar alumno y tutor".
/// MediatR lo encuentra solo porque implementa IRequestHandler.
/// Depende de interfaces (contratos), no de MySQL: así se respeta SOLID.
/// </summary>
public class RegistrarAlumnoHandler : IRequestHandler<RegistrarAlumnoCommand, RegistrarAlumnoResult>
{
    // Letras y números sin caracteres confusos (sin I, O, l, 0 ni 1),
    // para que la contraseña se pueda leer o dictar sin errores.
    private const string Alfabeto = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789";

    private readonly IAlumnoRepository _alumnos;
    private readonly IGrupoRepository _grupos;
    private readonly IPasswordHasher _hasher;

    // .NET entrega estas dependencias solo (inyección de dependencias).
    public RegistrarAlumnoHandler(
        IAlumnoRepository alumnos,
        IGrupoRepository grupos,
        IPasswordHasher hasher)
    {
        _alumnos = alumnos;
        _grupos = grupos;
        _hasher = hasher;
    }

    public async Task<RegistrarAlumnoResult> Handle(
        RegistrarAlumnoCommand request, CancellationToken cancellationToken)
    {
        // 1. Revisar los datos. Si algo falla, lanza ValidacionException.
        RegistrarAlumnoValidator.Validar(request);

        // 2. El grupo debe ser del profesor que registra.
        if (!await _grupos.PerteneceAProfesorAsync(request.IdGrupo, request.IdProfesor, cancellationToken))
            throw new ProhibidoException("El grupo no está asignado a este profesor.");

        // 3. El CURP del alumno no puede estar repetido.
        var curpAlumno = request.Curp.Trim().ToUpperInvariant();
        if (await _alumnos.ExistePorCurpAsync(curpAlumno, cancellationToken))
            throw new ConflictoException("Ya existe un alumno registrado con ese CURP.");

        // 4. Contraseña temporal aleatoria y su hash. Solo el hash se guarda.
        var passwordTemporal = GenerarPasswordTemporal();
        var hash = _hasher.Hash(passwordTemporal);

        // 5. Guardar todo en una sola transacción (lo hace el repositorio).
        var t = request.Tutor;
        var inscripcion = new NuevaInscripcion(
            request.IdGrupo,
            request.Nombre.Trim(),
            request.Apellido1.Trim(),
            request.Apellido2.Trim(),
            curpAlumno,
            request.FechaNacimiento.Date,
            request.Direccion.Trim(),
            t.Nombre.Trim(),
            t.Apellido1.Trim(),
            t.Apellido2.Trim(),
            t.Curp.Trim().ToUpperInvariant(),
            t.Telefono1.Trim(),
            string.IsNullOrWhiteSpace(t.Telefono2) ? null : t.Telefono2.Trim(),
            t.Direccion.Trim(),
            hash);

        var resultado = await _alumnos.InscribirAsync(inscripcion, cancellationToken);

        // 6. Número de lista: posición alfabética del alumno nuevo en su grupo.
        var lista = await _alumnos.ListarPorGrupoAsync(request.IdGrupo, cancellationToken);
        var numeroLista = lista.FirstOrDefault(a => a.IdAlumno == resultado.IdAlumno)?.NumeroLista ?? 0;

        // 7. Respuesta: el expediente es el usuario del tutor.
        return new RegistrarAlumnoResult(
            resultado.IdAlumno,
            resultado.Expediente,
            $"{request.Nombre.Trim()} {request.Apellido1.Trim()} {request.Apellido2.Trim()}",
            numeroLista,
            resultado.Expediente,
            passwordTemporal);
    }

    // Genera 10 caracteres con el generador criptográfico de .NET,
    // no con Random, porque una contraseña no debe ser predecible.
    private static string GenerarPasswordTemporal()
    {
        var caracteres = new char[10];
        for (var i = 0; i < caracteres.Length; i++)
            caracteres[i] = Alfabeto[RandomNumberGenerator.GetInt32(Alfabeto.Length)];
        return new string(caracteres);
    }
}