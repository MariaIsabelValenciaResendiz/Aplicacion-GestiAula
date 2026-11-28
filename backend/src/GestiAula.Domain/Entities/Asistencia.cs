using GestiAula.Domain.Enums;

namespace GestiAula.Domain.Entities;

/// <summary>
/// Pase de lista de UN alumno en UN día. Hay un solo registro por alumno y día
/// (índice único en la base de datos).
/// </summary>
public class Asistencia
{
    public int IdAsistencia { get; set; }

    // Es DateTime, pero solo importa la fecha (la columna es de tipo date).
    public DateTime Fecha { get; set; }

    public EstadoAsistencia Estado { get; set; }

    // Llave foránea hacia Alumno.
    public int IdAlumno { get; set; }
}
