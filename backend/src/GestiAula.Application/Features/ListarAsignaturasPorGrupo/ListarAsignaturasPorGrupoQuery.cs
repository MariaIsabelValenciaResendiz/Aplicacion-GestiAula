using MediatR;

namespace GestiAula.Application.Features.ListarAsignaturasPorGrupo;

/// <summary>
/// Query (CQRS): pide las asignaturas de un grupo.
/// IdProfesor sale de la sesión (no del cliente) para comprobar que el grupo es suyo.
/// </summary>
public record ListarAsignaturasPorGrupoQuery(int IdProfesor, int IdGrupo)
    : IRequest<IReadOnlyList<AsignaturaDto>>;
