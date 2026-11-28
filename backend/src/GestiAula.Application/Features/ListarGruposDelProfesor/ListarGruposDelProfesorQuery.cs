using MediatR;

namespace GestiAula.Application.Features.ListarGruposDelProfesor;

/// <summary>
/// Query (consulta que solo lee): los grupos asignados a un profesor.
/// IdProfesor lo asigna el Controller desde la sesión, no lo manda el usuario.
/// </summary>
public record ListarGruposDelProfesorQuery(int IdProfesor) : IRequest<IReadOnlyList<GrupoDto>>;