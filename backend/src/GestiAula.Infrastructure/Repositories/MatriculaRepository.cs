using GestiAula.Application.Common.Interfaces;
using GestiAula.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GestiAula.Infrastructure.Repositories;

/// <summary>Implementación (con Entity Framework) del contrato IMatriculaRepository.</summary>
public class MatriculaRepository : IMatriculaRepository
{
    private readonly GestiAulaDbContext _db;

    // El DbContext lo entrega .NET (inyección de dependencias).
    public MatriculaRepository(GestiAulaDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlySet<int>> ListarIdsAlumnosAsync(int idGrupo, CancellationToken ct)
    {
        var ids = await _db.Alumnos
            .AsNoTracking()
            .Where(a => a.IdGrupo == idGrupo)
            .Select(a => a.IdAlumno)
            .ToListAsync(ct);

        return ids.ToHashSet();
    }
}
