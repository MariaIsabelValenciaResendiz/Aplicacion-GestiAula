using MediatR;

namespace GestiAula.Application.Features.Alumnos.BuscarAlumnos;

// Busqueda vacía = los primeros alumnos en orden alfabético.
public record BuscarAlumnosQuery(string? Busqueda) : IRequest<IReadOnlyList<AlumnoBusquedaDto>>;
