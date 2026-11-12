namespace GestiAula.Application.Features.RegistrarAlumno;

/// <summary>
/// Respuesta del registro. Se muestra UNA sola vez al profesor,
/// para que le entregue al tutor su usuario (el expediente) y su contraseña temporal.
/// </summary>
public record RegistrarAlumnoResult(
    int IdAlumno,
    string Expediente,
    string NombreCompleto,
    int NumeroLista,
    string UsuarioTutor,
    string PasswordTemporal);