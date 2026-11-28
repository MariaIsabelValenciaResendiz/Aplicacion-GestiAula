using MediatR;

namespace GestiAula.Application.Features.ListarAlumnosPorGrupo;

/// <summary>
/// Query: los alumnos de un grupo, con su número de lista.
/// Se necesita el profesor para comprobar que el grupo sea suyo.
/// </summary>
public record ListarAlumnosPorGrupoQuery(int IdProfesor, int IdGrupo)
    : IRequest<IReadOnlyList<AlumnoListaDto>>;