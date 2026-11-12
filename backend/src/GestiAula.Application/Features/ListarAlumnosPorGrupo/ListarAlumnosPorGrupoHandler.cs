using GestiAula.Application.Common.Interfaces;
using GestiAula.Domain.Exceptions;
using MediatR;

namespace GestiAula.Application.Features.ListarAlumnosPorGrupo;

/// <summary>
/// Handler: devuelve la lista de alumnos del grupo, en orden alfabético.
/// Antes comprueba que el grupo pertenezca al profesor que consulta.
/// </summary>
public class ListarAlumnosPorGrupoHandler
    : IRequestHandler<ListarAlumnosPorGrupoQuery, IReadOnlyList<AlumnoListaDto>>
{
    private readonly IAlumnoRepository _alumnos;
    private readonly IGrupoRepository _grupos;

    public ListarAlumnosPorGrupoHandler(IAlumnoRepository alumnos, IGrupoRepository grupos)
    {
        _alumnos = alumnos;
        _grupos = grupos;
    }

    public async Task<IReadOnlyList<AlumnoListaDto>> Handle(
        ListarAlumnosPorGrupoQuery request, CancellationToken cancellationToken)
    {
        // Un profesor solo puede ver los alumnos de sus propios grupos.
        if (!await _grupos.PerteneceAProfesorAsync(request.IdGrupo, request.IdProfesor, cancellationToken))
            throw new ProhibidoException("El grupo no está asignado a este profesor.");

        return await _alumnos.ListarPorGrupoAsync(request.IdGrupo, cancellationToken);
    }
}