using MediatR;

namespace GestiAula.Application.Features.ObtenerReporteCalificaciones;

/// <summary>
/// Query (CQRS): pide el reporte de calificaciones de una materia.
/// IdProfesor sale de la sesión (no del cliente). Bimestre null = todo el ciclo.
/// </summary>
public record ObtenerReporteCalificacionesQuery(int IdProfesor, int IdAsignatura, int? Bimestre)
    : IRequest<ReporteCalificacionesDto>;
