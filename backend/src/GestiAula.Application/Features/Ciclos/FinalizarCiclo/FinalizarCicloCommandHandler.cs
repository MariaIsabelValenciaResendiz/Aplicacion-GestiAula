using GestiAula.Application.Common.Interfaces;
using GestiAula.Domain.Enums;
using GestiAula.Domain.Exceptions;
using MediatR;

namespace GestiAula.Application.Features.Ciclos.FinalizarCiclo;

public class FinalizarCicloCommandHandler : IRequestHandler<FinalizarCicloCommand, Unit>
{
    private readonly ICicloRepository _ciclos;

    public FinalizarCicloCommandHandler(ICicloRepository ciclos)
    {
        _ciclos = ciclos;
    }

    public async Task<Unit> Handle(FinalizarCicloCommand request, CancellationToken cancellationToken)
    {
        var ciclo = await _ciclos.ObtenerPorIdAsync(request.Id, cancellationToken)
            ?? throw new NoEncontradoException("No se encontró el ciclo escolar.");

        if (ciclo.Estado != EstadoCiclo.EnCurso)
        {
            throw new ConflictoException("Solo se puede finalizar un ciclo que está en curso.");
        }

        ciclo.Estado = EstadoCiclo.Finalizado;

        await _ciclos.GuardarCambiosAsync(cancellationToken);

        return Unit.Value;
    }
}