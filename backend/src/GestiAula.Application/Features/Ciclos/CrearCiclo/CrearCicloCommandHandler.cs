using GestiAula.Application.Common.Interfaces;
using GestiAula.Application.Common.Models;
using GestiAula.Domain.Entities;
using GestiAula.Domain.Enums;
using GestiAula.Domain.Exceptions;
using MediatR;

namespace GestiAula.Application.Features.Ciclos.CrearCiclo;

public class CrearCicloCommandHandler : IRequestHandler<CrearCicloCommand, CicloCreado>
{
    private readonly ICicloRepository _ciclos;

    public CrearCicloCommandHandler(ICicloRepository ciclos)
    {
        _ciclos = ciclos;
    }

    public async Task<CicloCreado> Handle(CrearCicloCommand request, CancellationToken cancellationToken)
    {
        var nombre = request.Nombre.Trim();

        if (await _ciclos.ExisteNombreAsync(nombre, cancellationToken))
        {
            throw new ConflictoException($"Ya existe el ciclo escolar {nombre}.");
        }

        // Las fechas no pueden coincidir ni traslaparse con las de otro ciclo.
        var traslapado = await _ciclos.BuscarCicloTraslapadoAsync(
            request.FechaInicio,
            request.FechaFin,
            0,
            cancellationToken);

        if (traslapado is not null)
        {
            throw new ConflictoException(
                $"Las fechas se traslapan con las del ciclo {traslapado}. Cada ciclo debe tener fechas propias.");
        }

        var ciclo = new CicloEscolar
        {
            Nombre = nombre,
            // Todo ciclo nuevo nace "Por iniciar"; el Director lo inicia después.
            Estado = EstadoCiclo.PorIniciar,
            FechaInicio = request.FechaInicio.Date,
            FechaFin = request.FechaFin.Date,
            Descripcion = string.IsNullOrWhiteSpace(request.Descripcion)
                ? null
                : request.Descripcion.Trim()
        };

        var gruposCopiados = await _ciclos.CrearAsync(
            ciclo,
            request.CopiarGruposDelCicloAnterior,
            cancellationToken);

        return new CicloCreado(ciclo.Id, gruposCopiados);
    }
}
