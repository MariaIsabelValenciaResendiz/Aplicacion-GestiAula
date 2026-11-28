using GestiAula.Application.Common.Interfaces;
using GestiAula.Domain.Exceptions;
using MediatR;

namespace GestiAula.Application.Features.ListarAsignaturasPorGrupo;

/// <summary>
/// Handler: devuelve las asignaturas de un grupo, solo si el grupo es del profesor.
/// Habla con las interfaces de repositorio, nunca con la base de datos directamente.
/// </summary>
public class ListarAsignaturasPorGrupoHandler
    : IRequestHandler<ListarAsignaturasPorGrupoQuery, IReadOnlyList<AsignaturaDto>>
{
    private readonly IGrupoRepository _grupos;
    private readonly IAsignaturaRepository _asignaturas;

    // .NET entrega los repositorios solos (inyección de dependencias).
    public ListarAsignaturasPorGrupoHandler(IGrupoRepository grupos, IAsignaturaRepository asignaturas)
    {
        _grupos = grupos;
        _asignaturas = asignaturas;
    }

    public async Task<IReadOnlyList<AsignaturaDto>> Handle(
        ListarAsignaturasPorGrupoQuery request, CancellationToken cancellationToken)
    {
        // Regla: un profesor solo ve las asignaturas de sus propios grupos.
        var esSuyo = await _grupos.PerteneceAProfesorAsync(
            request.IdGrupo, request.IdProfesor, cancellationToken);
        if (!esSuyo)
            throw new ProhibidoException("Ese grupo no pertenece al profesor.");

        return await _asignaturas.ListarPorGrupoAsync(request.IdGrupo, cancellationToken);
    }
}
