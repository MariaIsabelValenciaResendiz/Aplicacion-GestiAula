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
        return await (
            from alumno in _contexto.Alumnos.AsNoTracking()
            join grupo in _contexto.Grupos.AsNoTracking()
                on alumno.IdGrupo equals grupo.Id
            join tutor in _contexto.Tutores.AsNoTracking()
                on alumno.IdTutor equals tutor.IdTutor
            where alumno.IdAlumno == idAlumno
            select new AlumnoDelTutorDto
            {
                IdAlumno = alumno.IdAlumno,
                Expediente = alumno.Expediente,
                Nombre = alumno.Nombre,
                Apellido1 = alumno.Apellido1,
                Apellido2 = alumno.Apellido2,
                Curp = alumno.Curp,
                FechaNacimiento = alumno.FechaNacimiento,
                Direccion = alumno.Direccion,
                Grupo = grupo.Nombre,
                Grado = grupo.Grado,
                TutorNombre = tutor.Nombre,
                TutorApellido1 = tutor.Apellido1,
                TutorApellido2 = tutor.Apellido2,
                TutorTelefono1 = tutor.Telefono1,
                TutorTelefono2 = tutor.Telefono2
            })
            .FirstOrDefaultAsync(ct);
    }
}
