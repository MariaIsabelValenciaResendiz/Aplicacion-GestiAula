namespace GestiAula.Domain.Entities;

public class Grupo
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Grado { get; set; } = string.Empty;

    public int? DirectorId { get; set; }
    public Director? Director { get; set; }

    public int? ProfesorId { get; set; }
    public Profesor? Profesor { get; set; }

    // Ciclo escolar al que pertenece el grupo (opcional por ahora, para los grupos que ya existen).
    public int? CicloEscolarId { get; set; }
    public CicloEscolar? CicloEscolar { get; set; }
}