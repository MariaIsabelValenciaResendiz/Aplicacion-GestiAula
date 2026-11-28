using GestiAula.Application.Common.Interfaces;
using GestiAula.Application.Features.ListarGruposDelProfesor;
using GestiAula.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GestiAula.Infrastructure.Repositories;

/// <summary>
/// Implementación (con Entity Framework) del contrato IGrupoRepository.
/// Antes usaba Dapper con SQL escrito a mano; ahora EF arma las consultas con parámetros.
/// </summary>
public class GrupoRepository : IGrupoRepository
{
    private readonly GestiAulaDbContext _db;

    // El DbContext lo entrega .NET (inyección de dependencias).
    public GrupoRepository(GestiAulaDbContext db)
    {
        _db = db;
    }

    public Task<bool> PerteneceAProfesorAsync(int idGrupo, int idProfesor, CancellationToken ct) =>
        // ProfesorId es la columna de Grupo que guarda a su profesor.
        _db.Grupos.AnyAsync(g => g.Id == idGrupo && g.ProfesorId == idProfesor, ct);

    public async Task<IReadOnlyList<GrupoDto>> ListarPorProfesorAsync(int idProfesor, CancellationToken ct)
    {
        // AsNoTracking: solo lectura, es más rápido. Select arma directamente el DTO.
        return await _db.Grupos
            .AsNoTracking()
            .Where(g => g.ProfesorId == idProfesor)
            .OrderBy(g => g.Grado)
            .ThenBy(g => g.Nombre)
            .Select(g => new GrupoDto
            {
                IdGrupo = g.Id,
                Grado = g.Grado,
                Nombre = g.Nombre
            })
            .ToListAsync(ct);
    }
}
