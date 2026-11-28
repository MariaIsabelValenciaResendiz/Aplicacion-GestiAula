using GestiAula.Application.Common.Interfaces;
using GestiAula.Application.Common.Models;
using GestiAula.Domain.Exceptions;
using MediatR;

namespace GestiAula.Application.Features.Ciclos.ObtenerCiclo;

public class ObtenerCicloQueryHandler : IRequestHandler<ObtenerCicloQuery, CicloDetalle>
{
    private readonly ICicloRepository _ciclos;

    public ObtenerCicloQueryHandler(ICicloRepository ciclos)
    {
        _ciclos = ciclos;
    }

    public async Task<CicloDetalle> Handle(ObtenerCicloQuery request, CancellationToken cancellationToken)
    {
        return await _ciclos.ObtenerDetalleAsync(request.Id, cancellationToken)
            ?? throw new NoEncontradoException("No se encontró el ciclo escolar.");
    }
}