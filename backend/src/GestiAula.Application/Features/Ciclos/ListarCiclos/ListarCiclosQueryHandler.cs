using GestiAula.Application.Common.Interfaces;
using GestiAula.Application.Common.Models;
using MediatR;

namespace GestiAula.Application.Features.Ciclos.ListarCiclos;

public class ListarCiclosQueryHandler : IRequestHandler<ListarCiclosQuery, IReadOnlyList<CicloResumen>>
{
    private readonly ICicloRepository _ciclos;

    public ListarCiclosQueryHandler(ICicloRepository ciclos)
    {
        _ciclos = ciclos;
    }

    public Task<IReadOnlyList<CicloResumen>> Handle(
        ListarCiclosQuery request,
        CancellationToken cancellationToken)
    {
        return _ciclos.ListarAsync(request.Busqueda, request.Estado, cancellationToken);
    }
}