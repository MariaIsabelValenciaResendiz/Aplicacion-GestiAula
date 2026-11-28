using GestiAula.Application.Features.ConsultarAlumnoDelTutor;

namespace GestiAula.Application.Common.Interfaces;

/// <summary>
/// Contrato de acceso a datos de la vista del tutor. Application define QUÉ necesita;
/// Infrastructure (TutorRepository, con Entity Framework) define CÓMO se consulta.
/// </summary>
public interface ITutorRepository
{
    // Datos del alumno, su grupo y su tutor. Devuelve null si el alumno no existe.
    Task<AlumnoDelTutorDto?> ObtenerAlumnoAsync(int idAlumno, CancellationToken ct);
}
