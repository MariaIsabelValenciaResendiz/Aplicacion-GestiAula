namespace GestiAula.Domain.Entities;

/// <summary>
/// Calificación final de un alumno en una asignatura durante un periodo.
/// Su llave es compuesta: (IdAlumno, IdAsignatura, Periodo). Reemplaza a la tabla `cursa`.
/// </summary>
public class CalificacionFinal
{
    public int IdAlumno { get; set; }
    public int IdAsignatura { get; set; }

    // Texto del periodo (ej. "Bimestre 1"). Máximo 20 caracteres.
    public string Periodo { get; set; } = string.Empty;

    /// <summary>Calificación final de 0 a 10, calculada con los porcentajes de la asignatura.</summary>
    public decimal Calificacion { get; set; }
}
