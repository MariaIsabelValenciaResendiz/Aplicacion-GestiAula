namespace GestiAula.Domain.Entities;

/// <summary>
/// Una materia de un grupo (ej. "Matemáticas" de 5° A) con el peso, en porcentaje,
/// de cada parte de la calificación. Los tres porcentajes deben sumar 100
/// (lo exige una restricción CHECK en la base de datos).
/// Es una entidad: solo guarda datos, no tiene lógica.
/// </summary>
public class Asignatura
{
    public int IdAsignatura { get; set; }

    // Máximo 40 caracteres. No se repite dentro del mismo grupo.
    public string Nombre { get; set; } = string.Empty;

    /// <summary>% de la calificación final que aporta el promedio de actividades.</summary>
    public int PorcentajeActividades { get; set; }

    /// <summary>% de la calificación final que aporta el promedio de exámenes.</summary>
    public int PorcentajeExamenes { get; set; }

    /// <summary>% de la calificación final que aporta la asistencia.</summary>
    public int PorcentajeAsistencia { get; set; }

    // Llave foránea hacia Grupo: la materia pertenece a un grupo.
    public int IdGrupo { get; set; }
}
