using GestiAula.Application.Common.Interfaces;
using GestiAula.Application.Common.Models;
using MediatR;

namespace GestiAula.Application.Features.Docentes.ListarDocentes;

public class ListarDocentesQueryHandler : IRequestHandler<ListarDocentesQuery, IReadOnlyList<DocenteResumen>>
{
    private readonly IDocenteRepository _docentes;

    public ListarDocentesQueryHandler(IDocenteRepository docentes)
    {
        _docentes = docentes;
    }

    public Task<IReadOnlyList<DocenteResumen>> Handle(
        ListarDocentesQuery request,
        CancellationToken cancellationToken)
    {
        return _docentes.ListarAsync(request.SoloActivos, cancellationToken);
    }
}