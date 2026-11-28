using MediatR;

namespace GestiAula.Application.Features.RestablecerContrasenaTutor;

/// <summary>
/// Command (orden que modifica datos): generar una contraseña nueva para el Tutor de un alumno.
/// </summary>
/// <remarks>
/// IdProfesor NO lo manda el usuario: el Controller lo asigna desde la sesión.
/// </remarks>
public record RestablecerContrasenaTutorCommand(int IdProfesor, int IdAlumno)
    : IRequest<RestablecerContrasenaTutorResult>;
