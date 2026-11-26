using GestiAula.Application.Common.Interfaces;
using GestiAula.Application.Common.Models;
using GestiAula.Domain.Entities;
using GestiAula.Domain.Enums;
using GestiAula.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GestiAula.Infrastructure.Repositories;

public class CicloRepository : ICicloRepository
{
    private readonly GestiAulaDbContext _contexto;

    public CicloRepository(GestiAulaDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<IReadOnlyList<CicloResumen>> ListarAsync(
        string? busqueda,
        EstadoCiclo? estado,
        CancellationToken cancellationToken)
    {
        var consulta = _contexto.CiclosEscolares.AsNoTracking();

        if (estado.HasValue)
        {
            consulta = consulta.Where(c => c.Estado == estado.Value);
        }

        if (!string.IsNullOrWhiteSpace(busqueda))
        {
            var texto = busqueda.Trim();

            consulta = int.TryParse(texto, out var id)
                ? consulta.Where(c => c.Id == id || c.Nombre.Contains(texto))
                : consulta.Where(c => c.Nombre.Contains(texto));
        }

        return await consulta
            .OrderByDescending(c => c.Nombre)
            .Select(c => new CicloResumen(c.Id, c.Nombre, c.Estado, c.FechaInicio, c.FechaFin))
            .ToListAsync(cancellationToken);
    }

    public Task<CicloDetalle?> ObtenerDetalleAsync(int id, CancellationToken cancellationToken)
    {
        return _contexto.CiclosEscolares
            .AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => new CicloDetalle(
                c.Id,
                c.Nombre,
                c.Estado,
                c.FechaInicio,
                c.FechaFin,
                c.Descripcion))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public Task<CicloEscolar?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken)
    {
        return _contexto.CiclosEscolares.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public Task<bool> ExisteNombreAsync(string nombre, CancellationToken cancellationToken)
    {
        return _contexto.CiclosEscolares
            .AsNoTracking()
            .AnyAsync(c => c.Nombre == nombre, cancellationToken);
    }

    public Task<bool> HayCicloEnCursoAsync(CancellationToken cancellationToken)
    {
        return _contexto.CiclosEscolares
            .AsNoTracking()
            .AnyAsync(c => c.Estado == EstadoCiclo.EnCurso, cancellationToken);
    }

    public async Task<int> CrearAsync(
        CicloEscolar ciclo,
        bool copiarGruposDelCicloAnterior,
        CancellationToken cancellationToken)
    {
        var gruposCopiados = 0;

        if (copiarGruposDelCicloAnterior)
        {
            // El ciclo anterior es el de nombre inmediatamente menor ("2025-2026" va antes que "2026-2027").
            // Son pocos ciclos, así que se compara en memoria.
            var ciclos = await _contexto.CiclosEscolares
                .AsNoTracking()
                .Select(c => new { c.Id, c.Nombre })
                .ToListAsync(cancellationToken);

            var anterior = ciclos
                .Where(c => string.CompareOrdinal(c.Nombre, ciclo.Nombre) < 0)
                .OrderByDescending(c => c.Nombre)
                .FirstOrDefault();

            if (anterior is not null)
            {
                var grupos = await _contexto.Grupos
                    .AsNoTracking()
                    .Where(g => g.CicloEscolarId == anterior.Id)
                    .Select(g => new { g.Nombre, g.Grado, g.DirectorId })
                    .ToListAsync(cancellationToken);

                foreach (var grupo in grupos)
                {
                    // Se copia solo el grupo: sin alumnos y sin docente asignado.
                    _contexto.Grupos.Add(new Grupo
                    {
                        Nombre = grupo.Nombre,
                        Grado = grupo.Grado,
                        DirectorId = grupo.DirectorId,
                        CicloEscolar = ciclo
                    });
                }

                gruposCopiados = grupos.Count;
            }
        }

        _contexto.CiclosEscolares.Add(ciclo);

        // Un solo SaveChanges: o se guarda el ciclo con sus grupos, o no se guarda nada.
        await _contexto.SaveChangesAsync(cancellationToken);

        return gruposCopiados;
    }

    public Task GuardarCambiosAsync(CancellationToken cancellationToken)
    {
        return _contexto.SaveChangesAsync(cancellationToken);
    }
}