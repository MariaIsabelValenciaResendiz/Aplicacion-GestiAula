using GestiAula.Application.Common.Interfaces;
using GestiAula.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GestiAula.Infrastructure.Repositories;

public class BusquedaAlumnoRepository : IBusquedaAlumnoRepository
{
    private readonly GestiAulaDbContext _db;

    public BusquedaAlumnoRepository(GestiAulaDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<AlumnoBusquedaDato>> BuscarAsync(
        IReadOnlyList<string> terminos, int limite, CancellationToken cancellationToken)
    {
        var consulta = from a in _db.Alumnos.AsNoTracking()
                       join g in _db.Grupos.AsNoTracking() on a.IdGrupo equals g.Id
                       select new { Alumno = a, Grupo = g };

        foreach (var termino in terminos)
        {
            var t = termino;
            consulta = consulta.Where(x =>
                x.Alumno.Nombre.Contains(t)
                || x.Alumno.Apellido1.Contains(t)
                || x.Alumno.Apellido2.Contains(t)
                || x.Alumno.Expediente.Contains(t));
        }

        return await consulta
            .OrderBy(x => x.Alumno.Apellido1)
            .ThenBy(x => x.Alumno.Apellido2)
            .ThenBy(x => x.Alumno.Nombre)
            .Take(limite)
            .Select(x => new AlumnoBusquedaDato(
                x.Alumno.IdAlumno,
                x.Alumno.Expediente,
                x.Alumno.Nombre,
                x.Alumno.Apellido1,
                x.Alumno.Apellido2,
                x.Grupo.Grado,
                x.Grupo.Nombre,
                x.Grupo.CicloEscolar == null ? null : x.Grupo.CicloEscolar.Nombre))
            .ToListAsync(cancellationToken);
    }

    public Task<AlumnoDetalleDato?> ObtenerDetalleAsync(int alumnoId, CancellationToken cancellationToken)
    {
        return (from a in _db.Alumnos.AsNoTracking()
                join g in _db.Grupos.AsNoTracking() on a.IdGrupo equals g.Id
                where a.IdAlumno == alumnoId
                select new AlumnoDetalleDato(
                    a.IdAlumno,
                    a.Expediente,
                    a.Nombre,
                    a.Apellido1,
                    a.Apellido2,
                    a.Curp,
                    a.Direccion,
                    a.FechaNacimiento,
                    a.IdGrupo,
                    g.Grado,
                    g.Nombre,
                    g.CicloEscolar == null ? null : g.CicloEscolar.Nombre,
                    g.Profesor == null
                        ? null
                        : g.Profesor.Nombre + " " + g.Profesor.ApellidoPaterno + " " + g.Profesor.ApellidoMaterno))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TrabajoAlumnoDato>> ListarTrabajosAsync(
        int alumnoId, CancellationToken cancellationToken)
    {
        return await (from t in _db.Trabajos.AsNoTracking()
                      join s in _db.Asignaturas.AsNoTracking() on t.IdAsignatura equals s.IdAsignatura
                      where t.IdAlumno == alumnoId
                      orderby t.Fecha descending, t.IdTrabajo descending
                      select new TrabajoAlumnoDato(s.Nombre, t.Tipo, t.Nombre, t.Fecha, t.Calificacion))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<AsistenciaFechaDato>> ListarAsistenciasAsync(
        int alumnoId, CancellationToken cancellationToken)
    {
        return await _db.Asistencias
            .AsNoTracking()
            .Where(s => s.IdAlumno == alumnoId)
            .OrderBy(s => s.Fecha)
            .Select(s => new AsistenciaFechaDato(s.IdAlumno, s.Fecha, s.Estado))
            .ToListAsync(cancellationToken);
    }
}
