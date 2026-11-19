using GestiAula.Application.Common.Interfaces;
using GestiAula.Domain.Entities;
using GestiAula.Domain.Enums;
using GestiAula.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GestiAula.Infrastructure.Repositories;

/// <summary>Implementación (con Entity Framework) del contrato ITrabajoRepository.</summary>
public class TrabajoRepository : ITrabajoRepository
{
    private readonly GestiAulaDbContext _db;

    // El DbContext lo entrega .NET (inyección de dependencias).
    public TrabajoRepository(GestiAulaDbContext db)
    {
        _db = db;
    }

    public Task<bool> ExisteAsync(
        int idAsignatura, TipoTrabajo tipo, string nombre, DateTime fecha, CancellationToken ct) =>
        _db.Trabajos.AnyAsync(
            t => t.IdAsignatura == idAsignatura && t.Tipo == tipo && t.Nombre == nombre && t.Fecha == fecha, ct);

    public async Task AgregarVariosAsync(IReadOnlyCollection<Trabajo> trabajos, CancellationToken ct)
    {
        // SaveChanges guarda todas las filas en una sola transacción:
        // si una falla, no queda ninguna a medias.
        _db.Trabajos.AddRange(trabajos);
        await _db.SaveChangesAsync(ct);
    }
}
