using GestiAula.Application.Common.Interfaces;
using GestiAula.Application.Common.Models;
using MediatR;

namespace GestiAula.Application.Features.Grupos.ListarGrupos;

public class ListarGruposQueryHandler : IRequestHandler<ListarGruposQuery, IReadOnlyList<GrupoResumen>>
{
    private readonly IGrupoConsultaRepository _grupoConsultaRepository;

    public ListarGruposQueryHandler(IGrupoConsultaRepository grupoConsultaRepository)
    {
        _grupoConsultaRepository = grupoConsultaRepository;
    }

    public async Task<IReadOnlyList<GrupoResumen>> Handle(
        ListarGruposQuery request, CancellationToken cancellationToken)
    {
        return await _grupoConsultaRepository.ListarResumenAsync(cancellationToken);
    }
}