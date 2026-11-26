    using GestiAula.Application.Common.Interfaces;
using GestiAula.Application.Common.Models;
using GestiAula.Domain.Exceptions;
using MediatR;

namespace GestiAula.Application.Features.Docentes.BuscarDocente;

public class BuscarDocenteQueryHandler : IRequestHandler<BuscarDocenteQuery, DocenteDetalle>
{
    private readonly IDocenteRepository _docentes;

    public BuscarDocenteQueryHandler(IDocenteRepository docentes)
    {
        _docentes = docentes;
    }

    public async Task<DocenteDetalle> Handle(
        BuscarDocenteQuery request,
        CancellationToken cancellationToken)
    {
        return await _docentes.BuscarPorExpedienteAsync(request.Expediente.Trim(), cancellationToken)
            ?? throw new NoEncontradoException("No se encontró un docente con ese expediente.");
    }
}