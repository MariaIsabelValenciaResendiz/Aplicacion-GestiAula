using GestiAula.Domain.Entities;
using GestiAula.Domain.Enums;

namespace GestiAula.Application.Common.Interfaces;

/// <summary>Contrato (Application) de acceso a datos de trabajos (actividades y exámenes).</summary>
public interface ITrabajoRepository
{
    /// <summary>Indica si ya se registró un trabajo con ese tipo, nombre y fecha en la asignatura.</summary>
    Task<bool> ExisteAsync(int idAsignatura, TipoTrabajo tipo, string nombre, DateTime fecha, CancellationToken ct);

    /// <summary>Guarda todas las filas juntas (si una falla, no se guarda ninguna).</summary>
    Task AgregarVariosAsync(IReadOnlyCollection<Trabajo> trabajos, CancellationToken ct);
}
