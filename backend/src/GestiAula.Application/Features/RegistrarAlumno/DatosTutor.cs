namespace GestiAula.Application.Features.RegistrarAlumno;

/// <summary>
/// Datos del tutor que llegan dentro del formulario de Registrar alumno.
/// Es un record: una clase inmutable pensada para transportar datos.
/// </summary>
public record DatosTutor(
    string Nombre,
    string Apellido1,
    string Apellido2,
    string Curp,
    string Telefono1,
    string? Telefono2,
    string Direccion);