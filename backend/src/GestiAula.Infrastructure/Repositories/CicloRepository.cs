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

    public Task<string?> BuscarCicloTraslapadoAsync(
        DateTime fechaInicio,
        DateTime fechaFin,
        int excluirId,
        CancellationToken cancellationToken)
    {
        var inicio = fechaInicio.Date;
        var fin = fechaFin.Date;

        // Dos rangos se traslapan cuando cada uno empieza antes de que el otro termine.
        return _contexto.CiclosEscolares
            .AsNoTracking()
            .Where(c => c.Id != excluirId
                && c.FechaInicio != null
                && c.FechaFin != null
                && c.FechaInicio <= fin
                && c.FechaFin >= inicio)
            .OrderBy(c => c.FechaInicio)
            .Select(c => c.Nombre)
            .FirstOrDefaultAsync(cancellationToken);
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

    public async Task<int> PromoverAlumnosAsync(int cicloId, CancellationToken cancellationToken)
    {
        var nombre = await _contexto.CiclosEscolares
            .AsNoTracking()
            .Where(c => c.Id == cicloId)
            .Select(c => c.Nombre)
            .FirstOrDefaultAsync(cancellationToken);

        if (nombre is null)
        {
            return 0;
        }

        // El ciclo anterior es el de nombre inmediatamente menor, igual que al copiar los grupos.
        var ciclos = await _contexto.CiclosEscolares
            .AsNoTracking()
            .Select(c => new { c.Id, c.Nombre })
            .ToListAsync(cancellationToken);

        var anterior = ciclos
            .Where(c => string.CompareOrdinal(c.Nombre, nombre) < 0)
            .OrderByDescending(c => c.Nombre)
            .FirstOrDefault();

        if (anterior is null)
        {
            return 0;
        }

        var gruposAnteriores = await _contexto.Grupos
            .AsNoTracking()
            .Where(g => g.CicloEscolarId == anterior.Id)
            .Select(g => new { g.Id, g.Nombre, g.Grado, g.DirectorId })
            .ToListAsync(cancellationToken);

        var gruposNuevos = await _contexto.Grupos
            .AsNoTracking()
            .Where(g => g.CicloEscolarId == cicloId)
            .Select(g => new { g.Id, g.Nombre, g.Grado })
            .ToListAsync(cancellationToken);

        // Todo o nada: si algo falla, no se crea ningún grupo ni se mueve ningún alumno.
        await using var transaccion = await _contexto.Database.BeginTransactionAsync(cancellationToken);

        // 1. Grupos de destino que faltan en el ciclo nuevo (por ejemplo 2° A, si solo se copió 1° A).
        //    Solo se crean si el grupo de origen tiene alumnos que subir.
        var creados = new List<Grupo>();

        foreach (var origen in gruposAnteriores)
        {
            var grado = LeerGrado(origen.Grado);

            if (grado < 1 || grado >= 6)
            {
                continue;
            }

            var existe = gruposNuevos.Any(g => g.Nombre == origen.Nombre && LeerGrado(g.Grado) == grado + 1);

            if (existe || !await _contexto.Alumnos.AnyAsync(a => a.IdGrupo == origen.Id, cancellationToken))
            {
                continue;
            }

            var grupo = new Grupo
            {
                Nombre = origen.Nombre,
                Grado = (grado + 1).ToString(),
                DirectorId = origen.DirectorId,
                CicloEscolarId = cicloId
            };

            _contexto.Grupos.Add(grupo);
            creados.Add(grupo);
        }

        if (creados.Count > 0)
        {
            // Aquí MySQL les asigna su Id.
            await _contexto.SaveChangesAsync(cancellationToken);
        }

        var destinos = gruposNuevos
            .Select(g => new { g.Id, g.Nombre, Grado = LeerGrado(g.Grado) })
            .Concat(creados.Select(g => new { g.Id, g.Nombre, Grado = LeerGrado(g.Grado) }))
            .ToList();

        // 2. Se cambia el grupo de cada alumno. Conserva su expediente, su tutor y su cuenta;
        //    sus calificaciones anteriores siguen ligadas a las materias del grupo viejo.
        var promovidos = 0;

        foreach (var origen in gruposAnteriores)
        {
            var grado = LeerGrado(origen.Grado);

            if (grado < 1 || grado >= 6)
            {
                continue;
            }

            var destino = destinos.FirstOrDefault(d => d.Nombre == origen.Nombre && d.Grado == grado + 1);

            if (destino is null)
            {
                continue;
            }

            var alumnos = await _contexto.Alumnos
                .Where(a => a.IdGrupo == origen.Id)
                .ToListAsync(cancellationToken);

            foreach (var alumno in alumnos)
            {
                alumno.IdGrupo = destino.Id;
            }

            promovidos += alumnos.Count;
        }

        // También guarda el cambio de estado del ciclo, que estaba pendiente.
        await _contexto.SaveChangesAsync(cancellationToken);
        await transaccion.CommitAsync(cancellationToken);

        return promovidos;
    }

    // El grado se guarda como texto ("1", "2"...). Se toman solo los dígitos por si trae el símbolo °.
    private static int LeerGrado(string grado)
    {
        var digitos = new string(grado.Where(char.IsDigit).ToArray());
        return int.TryParse(digitos, out var numero) ? numero : 0;
    }

    public Task GuardarCambiosAsync(CancellationToken cancellationToken)
    {
        return _contexto.SaveChangesAsync(cancellationToken);
    }
}
