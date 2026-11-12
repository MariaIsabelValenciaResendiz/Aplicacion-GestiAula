namespace GestiAula.Application.Features.RegistrarAlumno;

/// <summary>
/// Paquete de datos que el Handler le entrega al repositorio para inscribir al alumno.
/// Ya viene validado y con la contraseña cifrada (hash); nunca en texto plano.
/// Un record es una clase inmutable pensada para transportar datos.
/// </summary>
public record NuevaInscripcion(
    int IdGrupo,
    string Nombre,
    string Apellido1,
    string Apellido2,
    string Curp,
    DateTime FechaNacimiento,
    string Direccion,
    string TutorNombre,
    string TutorApellido1,
    string TutorApellido2,
    string TutorCurp,
    string TutorTelefono1,
    string? TutorTelefono2,
    string TutorDireccion,
    string PasswordHash);