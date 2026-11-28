using GestiAula.Application.Common.Interfaces;
using GestiAula.Application.Common.Models;
using GestiAula.Domain.Entities;
using GestiAula.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using GestiAula.Domain.Enums;

namespace GestiAula.Infrastructure.Repositories;

public class DocenteRepository : IDocenteRepository
{
    private readonly GestiAulaDbContext _contexto;

    public DocenteRepository(GestiAulaDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<string> GenerarExpedienteAsync(CancellationToken cancellationToken)
    {
        var prefijo = DateTime.Now.Year.ToString();

        // El expediente del docente es su usuario y el del alumno es el usuario del tutor,
        // así que el consecutivo se calcula con las dos tablas para que nunca se repita.
        var ultimoDocente = await _contexto.Profesores
            .AsNoTracking()
            .Where(p => p.Expediente.StartsWith(prefijo))
            .OrderByDescending(p => p.Expediente)
            .Select(p => p.Expediente)
            .FirstOrDefaultAsync(cancellationToken);

        var ultimoAlumno = await _contexto.Alumnos
            .AsNoTracking()
            .Where(a => a.Expediente.StartsWith(prefijo))
            .OrderByDescending(a => a.Expediente)
            .Select(a => a.Expediente)
            .FirstOrDefaultAsync(cancellationToken);

        var mayor = Math.Max(Consecutivo(ultimoDocente, prefijo), Consecutivo(ultimoAlumno, prefijo));

        return prefijo + (mayor + 1).ToString("D4");
    }

    public Task<bool> ExisteCurpAsync(string curp, CancellationToken cancellationToken)
    {
        return _contexto.Profesores
            .AsNoTracking()
            .AnyAsync(p => p.Curp == curp, cancellationToken);
    }

    public Task<bool> ExisteCurpEnOtroDocenteAsync(string curp, int idDocente, CancellationToken cancellationToken)
    {
        return _contexto.Profesores
            .AsNoTracking()
            .AnyAsync(p => p.Curp == curp && p.Id != idDocente, cancellationToken);
    }

    public async Task<int> AgregarAsync(Profesor docente, CancellationToken cancellationToken)
    {
        _contexto.Profesores.Add(docente);
        await _contexto.SaveChangesAsync(cancellationToken);
        return docente.Id;
    }

    public async Task<IReadOnlyList<DocenteResumen>> ListarAsync(
        bool soloActivos,
        CancellationToken cancellationToken)
    {
        var consulta = _contexto.Profesores.AsNoTracking();

        if (soloActivos)
        {
            consulta = consulta.Where(p => p.Activo);
        }

        return await consulta
            .OrderBy(p => p.Expediente)
            .Select(p => new DocenteResumen(
                p.Id,
                p.Expediente,
                p.Nombre,
                p.ApellidoPaterno,
                p.ApellidoMaterno,
                p.Correo,
                p.Activo))
            .ToListAsync(cancellationToken);
    }

    public Task<DocenteDetalle?> BuscarPorExpedienteAsync(string expediente, CancellationToken cancellationToken)
    {
        return _contexto.Profesores
            .AsNoTracking()
            .Where(p => p.Expediente == expediente)
            .Select(p => new DocenteDetalle(
                p.Id,
                p.Expediente,
                p.Nombre,
                p.ApellidoPaterno,
                p.ApellidoMaterno,
                p.Curp,
                p.FechaNacimiento,
                p.Correo,
                p.Telefono1,
                p.Telefono2,
                p.Activo))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public Task<Profesor?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken)
    {
        return _contexto.Profesores.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

        public async Task LiberarGruposAsync(int idDocente, CancellationToken cancellationToken)
    {
        // Los grupos de ciclos finalizados conservan a su docente como historial.
        var grupos = await _contexto.Grupos
            .Where(g => g.ProfesorId == idDocente
                && (g.CicloEscolar == null || g.CicloEscolar.Estado != EstadoCiclo.Finalizado))
            .ToListAsync(cancellationToken);

        foreach (var grupo in grupos)
        {
            grupo.ProfesorId = null;
        }
    }

    public Task GuardarCambiosAsync(CancellationToken cancellationToken)
    {
        return _contexto.SaveChangesAsync(cancellationToken);
    }

    // Toma los últimos 4 dígitos de un expediente como "20260007" (devuelve 7). Sin expediente, 0.
    private static int Consecutivo(string? expediente, string prefijo)
    {
        if (expediente is null || expediente.Length <= prefijo.Length)
        {
            return 0;
        }

        return int.TryParse(expediente.AsSpan(prefijo.Length), out var numero) ? numero : 0;
    }
}