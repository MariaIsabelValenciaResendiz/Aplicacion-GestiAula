using GestiAula.Application.Common.Models;
using MediatR;

namespace GestiAula.Application.Features.Ciclos.ListarCiclos;

public class ListarCiclosQueryHandler : IRequestHandler<ListarCiclosQuery, IReadOnlyList<CicloEscolarResumen>>
{
    // Temporal: cuando exista la tabla de ciclos escolares, este Handler la consultará.
    public Task<IReadOnlyList<CicloEscolarResumen>> Handle(
        ListarCiclosQuery request, CancellationToken cancellationToken)
    {
        IReadOnlyList<CicloEscolarResumen> ciclos = new[]
        {
            new CicloEscolarResumen(2022, "2022-2023"),
            new CicloEscolarResumen(2023, "2023-2024")
        };

        return Task.FromResult(ciclos);
    }
}