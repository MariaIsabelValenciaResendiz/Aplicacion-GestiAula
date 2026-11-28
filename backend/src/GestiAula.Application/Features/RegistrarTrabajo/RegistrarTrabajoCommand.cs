using GestiAula.Domain.Enums;
using MediatR;

namespace GestiAula.Application.Features.RegistrarTrabajo;

/// <summary>Calificación de un alumno dentro del trabajo (una fila de la tabla de la pantalla).</summary>
public record CalificacionAlumnoDto(int IdAlumno, decimal Calificacion);

/// <summary>
/// Command (CQRS): orden de registrar una actividad o un examen con la calificación
/// de cada alumno. IdProfesor lo llena el Controller con el profesor de la sesión.
/// </summary>
public record RegistrarTrabajoCommand(
    int IdProfesor,
    TipoTrabajo Tipo,
    int IdAsignatura,
    DateTime Fecha,
    string Nombre,
    IReadOnlyList<CalificacionAlumnoDto> Calificaciones) : IRequest<RegistrarTrabajoResult>;

/// <summary>Respuesta: cuántas calificaciones se guardaron.</summary>
public record RegistrarTrabajoResult(int Guardados);
