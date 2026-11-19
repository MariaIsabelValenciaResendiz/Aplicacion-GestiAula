namespace GestiAula.Application.Features.ConsultarAlumnoDelTutor;

/// <summary>
/// Lo que ve el tutor: datos de su hijo, su grupo y sus propios datos de contacto.
/// Nunca incluye contraseñas ni hashes.
/// </summary>
public class AlumnoDelTutorDto
{
    public int IdAlumno { get; set; }
    public string Expediente { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Apellido1 { get; set; } = string.Empty;
    public string Apellido2 { get; set; } = string.Empty;
    public string Curp { get; set; } = string.Empty;
    public DateTime FechaNacimiento { get; set; }
    public string Direccion { get; set; } = string.Empty;

    // Datos del grupo del alumno.
    public string Grupo { get; set; } = string.Empty;
    public string Grado { get; set; } = string.Empty;

    // Datos del tutor.
    public string TutorNombre { get; set; } = string.Empty;
    public string TutorApellido1 { get; set; } = string.Empty;
    public string TutorApellido2 { get; set; } = string.Empty;
    public string TutorTelefono1 { get; set; } = string.Empty;
    public string? TutorTelefono2 { get; set; }
}
