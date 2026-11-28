namespace GestiAula.Application.Features.ListarAlumnosPorGrupo;

/// <summary>
/// DTO (objeto para transportar datos hacia la pantalla): una fila de la lista de alumnos.
/// No es una entidad: solo lleva lo que la pantalla muestra.
/// </summary>
public class AlumnoListaDto
{
    public int IdAlumno { get; set; }

    // No se guarda en la base: se calcula por orden alfabético de los apellidos.
    public int NumeroLista { get; set; }

    public string Nombre { get; set; } = string.Empty;

    // Apellido paterno, como lo muestra el diseño.
    public string Apellido1 { get; set; } = string.Empty;
}