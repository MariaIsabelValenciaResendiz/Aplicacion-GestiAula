namespace GestiAula.Application.Features.ListarAsignaturasPorGrupo;

/// <summary>
/// DTO: lo que la API devuelve de cada asignatura (la tabla "Asignaturas registradas").
/// Los nombres coinciden con los que usa Angular (idAsig, pctActividades...).
/// </summary>
public class AsignaturaDto
{
    public int IdAsig { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int PctActividades { get; set; }
    public int PctExamenes { get; set; }
    public int PctAsistencia { get; set; }
}
