using GestiAula.Application.Common.Interfaces;
using GestiAula.Application.Features.ListarAsignaturasPorGrupo;
using GestiAula.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GestiAula.Infrastructure.Repositories;

/// <summary>
/// Implementación (con Entity Framework) del contrato ICalificacionesRepository.
/// Solo lee datos (AsNoTracking); no calcula nada: eso lo hace el Handler.
/// </summary>
public class CalificacionesRepository : ICalificacionesRepository
{
    private readonly GestiAulaDbContext _db;

    // El DbContext lo entrega .NET (inyección de dependencias).
    public CalificacionesRepository(GestiAulaDbContext db)
    {
        _db = db;
    }

    public Task<AsignaturaDto?> ObtenerAsignaturaAsync(int idAsignatura, CancellationToken ct) =>
        _db.Asignaturas
            .AsNoTracking()
            .Where(a => a.IdAsignatura == idAsignatura)
            .Select(a => new AsignaturaDto
            {
                IdAsig = a.IdAsignatura,
                Nombre = a.Nombre,
                PctActividades = a.PorcentajeActividades,
                PctExamenes = a.PorcentajeExamenes,
                PctAsistencia = a.PorcentajeAsistencia
            })
            .FirstOrDefaultAsync(ct);

    public async Task<IReadOnlyList<TrabajoCalificadoDato>> ListarTrabajosAsync(
        int idAsignatura, DateTime? desde, DateTime? hasta, CancellationToken ct)
    {
        var consulta = _db.Trabajos.AsNoTracking().Where(t => t.IdAsignatura == idAsignatura);

        // El filtro de fechas solo se agrega si el profesor eligió un bimestre.
        if (desde.HasValue) consulta = consulta.Where(t => t.Fecha >= desde.Value);
        if (hasta.HasValue) consulta = consulta.Where(t => t.Fecha < hasta.Value);

        return await consulta
            .Select(t => new TrabajoCalificadoDato(t.IdAlumno, t.Tipo, t.Nombre, t.Fecha, t.Calificacion))
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<AsistenciaDato>> ListarAsistenciasAsync(
        int idGrupo, DateTime? desde, DateTime? hasta, CancellationToken ct)
    {
        // Solo las asistencias de los alumnos de ese grupo.
        var consulta = _db.Asistencias
            .AsNoTracking()
            .Where(s => _db.Alumnos.Any(al => al.IdAlumno == s.IdAlumno && al.IdGrupo == idGrupo));

        if (desde.HasValue) consulta = consulta.Where(s => s.Fecha >= desde.Value);
        if (hasta.HasValue) consulta = consulta.Where(s => s.Fecha < hasta.Value);

        return await consulta
            .Select(s => new AsistenciaDato(s.IdAlumno, s.Estado))
            .ToListAsync(ct);
    }
}
