namespace GestiAula.Application.Features.ConsultarAlumnoDelTutor;

/// <summary>
/// Lo que ve el tutor en la barra superior de su pantalla: su hijo, el grupo y el profesor.
/// Nunca incluye contraseñas ni hashes.
/// </summary>
public class AlumnoDelTutorDto
{
    public string Nombre { get; set; } = string.Empty;
    public string Apellido1 { get; set; } = string.Empty;
    public string Apellido2 { get; set; } = string.Empty;

    // Posición del alumno en la lista del grupo (orden alfabético).
    // No se guarda en la base: se calcula cada vez.
    public int NumeroLista { get; set; }

    // Grado y grupo por separado (por ejemplo "5" y "A"); la pantalla los muestra como "5° A".
    public string Grado { get; set; } = string.Empty;
    public string Grupo { get; set; } = string.Empty;

    // Nombre completo del profesor del grupo. Es null si el grupo aún no tiene profesor.
    public string? Profesor { get; set; }

    // Nombre completo del tutor (responsable del alumno). Lo usa el encabezado de la pantalla,
    // porque el nombre que llega en el login es el del alumno.
    public string Tutor { get; set; } = string.Empty;
}
