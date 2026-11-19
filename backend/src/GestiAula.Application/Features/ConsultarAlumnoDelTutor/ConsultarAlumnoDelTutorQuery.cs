using MediatR;

namespace GestiAula.Application.Features.ConsultarAlumnoDelTutor;

/// <summary>
/// Query: pide los datos del alumno (hijo del tutor) a partir de su id.
/// Solo lee, no modifica nada.
/// </summary>
public record ConsultarAlumnoDelTutorQuery(int IdAlumno) : IRequest<AlumnoDelTutorDto>;
