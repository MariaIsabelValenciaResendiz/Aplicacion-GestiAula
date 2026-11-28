namespace GestiAula.Application.Features.RestablecerContrasenaTutor;

/// <summary>
/// Respuesta: el usuario del Tutor (expediente del alumno) y su contraseña nueva.
/// Es la única vez que la contraseña se puede ver: en la base solo queda su hash.
/// </summary>
public record RestablecerContrasenaTutorResult(int IdAlumno, string Usuario, string PasswordTemporal);
