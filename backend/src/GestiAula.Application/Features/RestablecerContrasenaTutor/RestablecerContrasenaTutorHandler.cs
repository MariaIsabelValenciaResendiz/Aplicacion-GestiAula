using System.Security.Cryptography;
using GestiAula.Application.Common.Interfaces;
using GestiAula.Domain.Exceptions;
using MediatR;

namespace GestiAula.Application.Features.RestablecerContrasenaTutor;

/// <summary>
/// Handler: ejecuta el caso de uso "restablecer la contraseña del Tutor".
/// La contraseña guardada es un hash (BCrypt) y no se puede revertir, por eso no se "consulta":
/// se genera una nueva, se guarda su hash y se muestra una sola vez al profesor.
/// </summary>
public class RestablecerContrasenaTutorHandler
    : IRequestHandler<RestablecerContrasenaTutorCommand, RestablecerContrasenaTutorResult>
{
    // Mismo alfabeto que al registrar al alumno: sin I, O, l, 0 ni 1.
    private const string Alfabeto = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789";

    private readonly IAlumnoRepository _alumnos;
    private readonly IGrupoRepository _grupos;
    private readonly IPasswordHasher _hasher;

    public RestablecerContrasenaTutorHandler(
        IAlumnoRepository alumnos,
        IGrupoRepository grupos,
        IPasswordHasher hasher)
    {
        _alumnos = alumnos;
        _grupos = grupos;
        _hasher = hasher;
    }

    public async Task<RestablecerContrasenaTutorResult> Handle(
        RestablecerContrasenaTutorCommand request, CancellationToken cancellationToken)
    {
        // 1. El alumno debe estar en un grupo de este profesor.
        //    Si no existe se responde lo mismo, para no revelar qué alumnos hay.
        var alumno = await _alumnos.ObtenerCuentaAsync(request.IdAlumno, cancellationToken);
        if (alumno is null ||
            !await _grupos.PerteneceAProfesorAsync(alumno.IdGrupo, request.IdProfesor, cancellationToken))
            throw new ProhibidoException("El alumno no pertenece a un grupo de este profesor.");

        // 2. Contraseña nueva aleatoria y su hash. Solo el hash se guarda.
        var passwordTemporal = GenerarPasswordTemporal();
        var hash = _hasher.Hash(passwordTemporal);

        // 3. Se reemplaza el hash de la cuenta del Tutor.
        var filas = await _alumnos.ActualizarPasswordTutorAsync(request.IdAlumno, hash, cancellationToken);
        if (filas == 0)
            throw new ConflictoException("El alumno no tiene una cuenta de acceso para su Tutor.");

        // 4. El usuario del Tutor es el expediente del alumno.
        return new RestablecerContrasenaTutorResult(request.IdAlumno, alumno.Expediente, passwordTemporal);
    }

    // 10 caracteres con el generador criptográfico de .NET (no con Random).
    private static string GenerarPasswordTemporal()
    {
        var caracteres = new char[10];
        for (var i = 0; i < caracteres.Length; i++)
            caracteres[i] = Alfabeto[RandomNumberGenerator.GetInt32(Alfabeto.Length)];
        return new string(caracteres);
    }
}
