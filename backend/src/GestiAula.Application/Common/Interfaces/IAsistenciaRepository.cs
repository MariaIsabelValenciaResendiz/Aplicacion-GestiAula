using GestiAula.Domain.Entities;

namespace GestiAula.Application.Common.Interfaces;

/// <summary>Contrato (Application) de acceso a datos de asistencia.</summary>
public interface IAsistenciaRepository
{
    /// <summary>
    /// Guarda el pase de lista de un día. Si un alumno ya tenía registro ese día,
    /// se actualiza su estado; si no, se crea. Todo en una sola operación.
    /// </summary>
    Task GuardarAsync(DateTime fecha, IReadOnlyCollection<Asistencia> registros, CancellationToken ct);
}
