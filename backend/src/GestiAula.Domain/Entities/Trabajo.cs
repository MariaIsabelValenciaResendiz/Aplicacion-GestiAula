using GestiAula.Domain.Enums;

namespace GestiAula.Domain.Entities;

/// <summary>
/// Calificación de UN alumno en UN trabajo (actividad o examen) de una asignatura.
/// Cuando el profesor califica a todo el grupo se crea una fila por alumno.
/// </summary>
public class Trabajo
{
    public int IdTrabajo { get; set; }

    public TipoTrabajo Tipo { get; set; }

    // Máximo 40 caracteres (ej. "Sumas con decimales", "Parcial 1").
    public string Nombre { get; set; } = string.Empty;

    // Es DateTime, pero solo importa la fecha.
    public DateTime Fecha { get; set; }

    /// <summary>Calificación de 0 a 10, con decimales (restricción CHECK en la base).</summary>
    public decimal Calificacion { get; set; }

    // Llaves foráneas hacia Alumno y Asignatura.
    public int IdAlumno { get; set; }
    public int IdAsignatura { get; set; }
}
