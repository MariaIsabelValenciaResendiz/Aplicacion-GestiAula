using MediatR;

namespace GestiAula.Application.Features.ConsultarAlumnoDelTutor;

/// <summary>
/// Query: pide los datos del alumno del tutor que inició sesión.
/// No lleva datos: el alumno se obtiene del usuario autenticado, no de la petición.
/// </summary>
public record ConsultarAlumnoDelTutorQuery : IRequest<AlumnoDelTutorDto>;
