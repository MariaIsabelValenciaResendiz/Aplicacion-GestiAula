using GestiAula.Application.Common.Interfaces;
using GestiAula.Application.Common.Models;
using GestiAula.Domain.Exceptions;
using MediatR;

namespace GestiAula.Application.Features.Grupos.ListarGruposDelCiclo;

public class ListarGruposDelCicloQueryHandler
    : IRequestHandler<ListarGruposDelCicloQuery, IReadOnlyList<GrupoCicloResumen>>
{
    private readonly ICicloRepository _ciclos;
    private readonly IGrupoCicloRepository _grupos;

    public ListarGruposDelCicloQueryHandler(ICicloRepository ciclos, IGrupoCicloRepository grupos)
    {
        _ciclos = ciclos;
        _grupos = grupos;
    }

    public async Task<IReadOnlyList<GrupoCicloResumen>> Handle(
        ListarGruposDelCicloQuery request,
        CancellationToken cancellationToken)
    {
        // Si el ciclo no existe, es un 404 y no una lista vacía.
        if (await _ciclos.ObtenerDetalleAsync(request.CicloId, cancellationToken) is null)
        {
            throw new NoEncontradoException("No se encontró el ciclo escolar.");
        }

        return await _grupos.ListarPorCicloAsync(request.CicloId, cancellationToken);
    }
}