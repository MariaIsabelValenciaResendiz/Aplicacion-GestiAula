using GestiAula.Application.Common.Interfaces;
using GestiAula.Application.Common.Models;
using GestiAula.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GestiAula.Infrastructure.Repositories;

public class GrupoConsultaRepository : IGrupoConsultaRepository
{
    private readonly GestiAulaDbContext _contexto;

    public GrupoConsultaRepository(GestiAulaDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<IReadOnlyList<GrupoResumen>> ListarResumenAsync(CancellationToken cancellationToken)
    {
        return await _contexto.Grupos
            .AsNoTracking()
            .OrderBy(g => g.Grado)
            .ThenBy(g => g.Nombre)
            .Select(g => new GrupoResumen(
                g.Id,
                g.Nombre,
                g.Grado,
                _contexto.Profesores
                    .Where(p => p.Id == g.ProfesorId)
                    .Select(p => p.Nombre + " " + p.ApellidoPaterno)
                    .FirstOrDefault(),
                _contexto.Alumnos.Count(a => a.IdGrupo == g.Id)))
            .ToListAsync(cancellationToken);
    }
}