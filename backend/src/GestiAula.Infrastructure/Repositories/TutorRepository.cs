using GestiAula.Application.Common.Interfaces;
using GestiAula.Application.Features.ConsultarAlumnoDelTutor;
using GestiAula.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GestiAula.Infrastructure.Repositories;

/// <summary>
/// Implementación con Entity Framework del contrato ITutorRepository.
/// Es de solo lectura, por eso usa AsNoTracking.
/// </summary>
public class TutorRepository : ITutorRepository
{
    private readonly GestiAulaDbContext _contexto;

    public TutorRepository(GestiAulaDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<AlumnoDelTutorDto?> ObtenerAlumnoAsync(int idAlumno, CancellationToken ct)
    {
        // 1. El alumno, su grupo y el profesor del grupo (que puede no existir).
        var alumno = await (
            from a in _contexto.Alumnos.AsNoTracking()
            join g in _contexto.Grupos.AsNoTracking()
                on a.IdGrupo equals g.Id
            join t in _contexto.Tutores.AsNoTracking()
                on a.IdTutor equals t.IdTutor
            where a.IdAlumno == idAlumno
            select new
            {
                a.Nombre,
                a.Apellido1,
                a.Apellido2,
                a.IdGrupo,
                Tutor = t.Nombre + " " + t.Apellido1 + " " + t.Apellido2,
                g.Grado,
                Grupo = g.Nombre,
                Profesor = g.Profesor == null
                    ? null
                    : g.Profesor.Nombre + " " + g.Profesor.ApellidoPaterno + " " + g.Profesor.ApellidoMaterno
            })
            .FirstOrDefaultAsync(ct);

        if (alumno is null)
            return null;

        // 2. Número de lista: posición del alumno en el orden alfabético del grupo.
        var idsDelGrupo = await _contexto.Alumnos
            .AsNoTracking()
            .Where(x => x.IdGrupo == alumno.IdGrupo)
            .OrderBy(x => x.Apellido1)
            .ThenBy(x => x.Apellido2)
            .ThenBy(x => x.Nombre)
            .Select(x => x.IdAlumno)
            .ToListAsync(ct);

        return new AlumnoDelTutorDto
        {
            Nombre = alumno.Nombre,
            Apellido1 = alumno.Apellido1,
            Apellido2 = alumno.Apellido2,
            NumeroLista = idsDelGrupo.IndexOf(idAlumno) + 1,
            Grado = alumno.Grado,
            Grupo = alumno.Grupo,
            Profesor = alumno.Profesor,
            Tutor = alumno.Tutor
        };
    }
}
