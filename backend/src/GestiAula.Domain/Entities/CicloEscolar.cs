using GestiAula.Domain.Enums;

namespace GestiAula.Domain.Entities;

/// <summary>
/// Un ciclo escolar (por ejemplo "2024-2025"). Cada ciclo tiene sus propios grupos.
/// Las fechas pueden estar vacías mientras el ciclo está "Por iniciar".
/// </summary>
public class CicloEscolar
{
    public int Id { get; set; }

    // Texto con el formato "2024-2025". No se repite.
    public string Nombre { get; set; } = string.Empty;

    public EstadoCiclo Estado { get; set; }

    // Es DateTime, pero solo importa la fecha.
    public DateTime? FechaInicio { get; set; }
    public DateTime? FechaFin { get; set; }

    public string? Descripcion { get; set; }
}