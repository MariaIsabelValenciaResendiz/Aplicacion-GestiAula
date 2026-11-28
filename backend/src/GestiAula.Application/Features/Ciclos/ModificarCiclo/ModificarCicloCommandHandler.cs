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

        // Solo se revisa el traslape si las fechas cambiaron, para poder editar la descripción
        // de un ciclo ya existente sin que se bloquee.
        var cambioFechas = ciclo.FechaInicio != request.FechaInicio.Date
            || ciclo.FechaFin != request.FechaFin.Date;

        if (cambioFechas)
        {
            var traslapado = await _ciclos.BuscarCicloTraslapadoAsync(
                request.FechaInicio,
                request.FechaFin,
                ciclo.Id,
                cancellationToken);

            if (traslapado is not null)
            {
                throw new ConflictoException(
                    $"Las fechas se traslapan con las del ciclo {traslapado}. Cada ciclo debe tener fechas propias.");
            }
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
