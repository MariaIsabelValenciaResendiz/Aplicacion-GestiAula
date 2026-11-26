using GestiAula.Application.Common.Interfaces;
using GestiAula.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GestiAula.Infrastructure.Repositories;

public class InformacionGrupoRepository : IInformacionGrupoRepository
{
    private readonly GestiAulaDbContext _db;

    public InformacionGrupoRepository(GestiAulaDbContext db)
    {
        _db = db;
    }

    public Task<GrupoInformacionDato?> ObtenerGrupoAsync(int grupoId, CancellationToken cancellationToken)
    {
        return _db.Grupos
            .AsNoTracking()
            .Where(g => g.Id == grupoId)
            .Select(g => new GrupoInformacionDato(
                g.Id,
                g.Nombre,
                g.Grado,
                g.CicloEscolar == null ? null : g.CicloEscolar.Nombre))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<MateriaDato>> ListarMateriasAsync(int grupoId, CancellationToken cancellationToken)
    {
        return await _db.Asignaturas
            .AsNoTracking()
            .Where(a => a.IdGrupo == grupoId)
            .OrderBy(a => a.IdAsignatura)
            .Select(a => new MateriaDato(
                a.IdAsignatura,
                a.Nombre,
                a.PorcentajeActividades,
                a.PorcentajeExamenes,
                a.PorcentajeAsistencia))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<AlumnoDato>> ListarAlumnosAsync(int grupoId, CancellationToken cancellationToken)
    {
        return await _db.Alumnos
            .AsNoTracking()
            .Where(a => a.IdGrupo == grupoId)
            .OrderBy(a => a.Apellido1)
            .ThenBy(a => a.Apellido2)
            .ThenBy(a => a.Nombre)
            .Select(a => new AlumnoDato(a.IdAlumno, a.Nombre, a.Apellido1, a.Apellido2))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TrabajoGrupoDato>> ListarTrabajosAsync(
        int grupoId, DateTime desde, DateTime hasta, CancellationToken cancellationToken)
    {
        return await _db.Trabajos
            .AsNoTracking()
            .Where(t => _db.Asignaturas.Any(a => a.IdAsignatura == t.IdAsignatura && a.IdGrupo == grupoId)
                && t.Fecha >= desde
                && t.Fecha < hasta)
            .Select(t => new TrabajoGrupoDato(t.IdAlumno, t.IdAsignatura, t.Tipo, t.Fecha, t.Calificacion))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<AsistenciaFechaDato>> ListarAsistenciasAsync(
        int grupoId, DateTime desde, DateTime hasta, CancellationToken cancellationToken)
    {
        return await _db.Asistencias
            .AsNoTracking()
            .Where(s => _db.Alumnos.Any(al => al.IdAlumno == s.IdAlumno && al.IdGrupo == grupoId)
                && s.Fecha >= desde
                && s.Fecha < hasta)
            .Select(s => new AsistenciaFechaDato(s.IdAlumno, s.Fecha, s.Estado))
            .ToListAsync(cancellationToken);
    }
}