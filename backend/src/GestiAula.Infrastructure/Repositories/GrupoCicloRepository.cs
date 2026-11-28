using GestiAula.Application.Common.Interfaces;
using GestiAula.Application.Common.Models;
using GestiAula.Domain.Entities;
using GestiAula.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GestiAula.Infrastructure.Repositories;

public class GrupoCicloRepository : IGrupoCicloRepository
{
    private readonly GestiAulaDbContext _contexto;

    public GrupoCicloRepository(GestiAulaDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<IReadOnlyList<GrupoCicloResumen>> ListarPorCicloAsync(
        int cicloId,
        CancellationToken cancellationToken)
    {
        return await _contexto.Grupos
            .AsNoTracking()
            .Where(g => g.CicloEscolarId == cicloId)
            .OrderBy(g => g.Grado)
            .ThenBy(g => g.Nombre)
            .Select(g => new GrupoCicloResumen(
                g.Id,
                g.Nombre,
                g.Grado,
                g.ProfesorId,
                g.Profesor == null
                    ? null
                    : g.Profesor.Nombre + " " + g.Profesor.ApellidoPaterno + " " + g.Profesor.ApellidoMaterno,
                _contexto.Alumnos.Count(a => a.IdGrupo == g.Id)))
            .ToListAsync(cancellationToken);
    }

    public Task<Grupo?> ObtenerConCicloAsync(int grupoId, CancellationToken cancellationToken)
    {
        return _contexto.Grupos
            .Include(g => g.CicloEscolar)
            .FirstOrDefaultAsync(g => g.Id == grupoId, cancellationToken);
    }

    public Task GuardarCambiosAsync(CancellationToken cancellationToken)
    {
        return _contexto.SaveChangesAsync(cancellationToken);
    }
}