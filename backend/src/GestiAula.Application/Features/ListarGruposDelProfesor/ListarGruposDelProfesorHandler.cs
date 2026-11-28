using GestiAula.Application.Common.Interfaces;
using MediatR;

namespace GestiAula.Application.Features.ListarGruposDelProfesor;

/// <summary>
/// Handler: obtiene los grupos del profesor para llenar el selector de la pantalla.
/// Solo habla con la interfaz del repositorio, no con MySQL.
/// </summary>
public class ListarGruposDelProfesorHandler
    : IRequestHandler<ListarGruposDelProfesorQuery, IReadOnlyList<GrupoDto>>
{
    private readonly IGrupoRepository _grupos;

    // .NET entrega el repositorio solo (inyección de dependencias).
    public ListarGruposDelProfesorHandler(IGrupoRepository grupos)
    {
        _grupos = grupos;
    }

    public Task<IReadOnlyList<GrupoDto>> Handle(
        ListarGruposDelProfesorQuery request, CancellationToken cancellationToken)
    {
        return _grupos.ListarPorProfesorAsync(request.IdProfesor, cancellationToken);
    }
}