using MediatR;

namespace GestiAula.Application.Features.Alumnos.ObtenerDetalleAlumno;

public record ObtenerDetalleAlumnoQuery(int AlumnoId) : IRequest<AlumnoDetalleDto>;
