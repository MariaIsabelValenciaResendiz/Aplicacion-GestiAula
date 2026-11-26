using GestiAula.Application.Common.Interfaces;
using GestiAula.Domain.Enums;
using GestiAula.Domain.Exceptions;
using MediatR;

namespace GestiAula.Application.Features.Ciclos.ModificarCiclo;

public class ModificarCicloCommandHandler : IRequestHandler<ModificarCicloCommand, Unit>
{
    private readonly ICicloRepository _ciclos;

    public ModificarCicloCommandHandler(ICicloRepository ciclos)
    {
        _ciclos = ciclos;
    }

    public async Task<Unit> Handle(ModificarCicloCommand request, CancellationToken cancellationToken)
    {
        var ciclo = await _ciclos.ObtenerPorIdAsync(request.Id, cancellationToken)
            ?? throw new NoEncontradoException("No se encontró el ciclo escolar.");

        if (ciclo.Estado == EstadoCiclo.Finalizado)
        {
            throw new ConflictoException("Un ciclo finalizado ya no se puede modificar.");
        }

        ciclo.FechaInicio = request.FechaInicio.Date;
        ciclo.FechaFin = request.FechaFin.Date;
        ciclo.Descripcion = string.IsNullOrWhiteSpace(request.Descripcion)
            ? null
            : request.Descripcion.Trim();

        await _ciclos.GuardarCambiosAsync(cancellationToken);

        return Unit.Value;
    }
}