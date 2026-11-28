using GestiAula.Application.Common.Interfaces;
using GestiAula.Application.Features.ListarAsignaturasPorGrupo;
using GestiAula.Domain.Entities;
using GestiAula.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GestiAula.Infrastructure.Repositories;

/// <summary>
/// Implementación (con Entity Framework) del contrato IAsignaturaRepository.
/// EF arma las consultas con parámetros: nunca se pega texto del usuario dentro del SQL.
/// </summary>
public class AsignaturaRepository : IAsignaturaRepository
{
    private readonly GestiAulaDbContext _db;

    // El DbContext lo entrega .NET (inyección de dependencias).
    public AsignaturaRepository(GestiAulaDbContext db)
    {
        _db = db;
    }

    public Task<bool> ExisteNombreEnGrupoAsync(int idGrupo, string nombre, CancellationToken ct) =>
        _db.Asignaturas.AnyAsync(a => a.IdGrupo == idGrupo && a.Nombre == nombre, ct);

    public async Task<int> AgregarAsync(Asignatura asignatura, CancellationToken ct)
    {
        _db.Asignaturas.Add(asignatura);
        await _db.SaveChangesAsync(ct);

        // Tras guardar, EF llena el Id que generó MySQL.
        return asignatura.IdAsignatura;
    }

    public async Task<IReadOnlyList<AsignaturaDto>> ListarPorGrupoAsync(int idGrupo, CancellationToken ct)
    {
        // AsNoTracking: solo lectura, es más rápido. Select arma directamente el DTO.
        return await _db.Asignaturas
            .AsNoTracking()
            .Where(a => a.IdGrupo == idGrupo)
            .OrderBy(a => a.Nombre)
            .Select(a => new AsignaturaDto
            {
                IdAsig = a.IdAsignatura,
                Nombre = a.Nombre,
                PctActividades = a.PorcentajeActividades,
                PctExamenes = a.PorcentajeExamenes,
                PctAsistencia = a.PorcentajeAsistencia
            })
            .ToListAsync(ct);
    }

    public Task<int?> ObtenerIdGrupoAsync(int idAsignatura, CancellationToken ct) =>
        _db.Asignaturas
            .AsNoTracking()
            .Where(a => a.IdAsignatura == idAsignatura)
            .Select(a => (int?)a.IdGrupo)
            .FirstOrDefaultAsync(ct);
}
