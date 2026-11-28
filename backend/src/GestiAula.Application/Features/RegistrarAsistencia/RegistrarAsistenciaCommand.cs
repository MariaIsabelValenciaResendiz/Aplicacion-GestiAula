using GestiAula.Domain.Enums;
using MediatR;

namespace GestiAula.Application.Features.RegistrarAsistencia;

/// <summary>Estado de un alumno en el pase de lista (una fila de la tabla de la pantalla).</summary>
public record RegistroAsistenciaDto(int IdAlumno, EstadoAsistencia Estado);

/// <summary>
/// Command (CQRS): orden de guardar el pase de lista de un grupo en una fecha.
/// IdProfesor lo llena el Controller con el profesor de la sesión.
/// </summary>
public record RegistrarAsistenciaCommand(
    int IdProfesor,
    int IdGrupo,
    DateTime Fecha,
    IReadOnlyList<RegistroAsistenciaDto> Registros) : IRequest<RegistrarAsistenciaResult>;

/// <summary>Respuesta: cuántos alumnos quedaron registrados.</summary>
public record RegistrarAsistenciaResult(int Guardados);
