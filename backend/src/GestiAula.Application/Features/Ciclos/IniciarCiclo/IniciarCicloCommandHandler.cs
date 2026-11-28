using GestiAula.Application.Common.Interfaces;
using GestiAula.Domain.Enums;
using GestiAula.Domain.Exceptions;
using MediatR;

namespace GestiAula.Application.Features.Ciclos.IniciarCiclo;

public class IniciarCicloCommandHandler : IRequestHandler<IniciarCicloCommand, Unit>
{
    private readonly ICicloRepository _ciclos;

    public IniciarCicloCommandHandler(ICicloRepository ciclos)
    {
        _ciclos = ciclos;
    }

    public async Task<Unit> Handle(IniciarCicloCommand request, CancellationToken cancellationToken)
    {
        var ciclo = await _ciclos.ObtenerPorIdAsync(request.Id, cancellationToken)
            ?? throw new NoEncontradoException("No se encontró el ciclo escolar.");

        if (ciclo.Estado != EstadoCiclo.PorIniciar)
        {
            throw new ConflictoException("Solo se puede iniciar un ciclo que está por iniciar.");
        }

        if (await _ciclos.HayCicloEnCursoAsync(cancellationToken))
        {
            throw new ConflictoException("Ya hay un ciclo en curso. Finalízalo antes de iniciar otro.");
        }

        ciclo.Estado = EstadoCiclo.EnCurso;

        // Los alumnos del ciclo anterior suben de grado. Esa operación guarda en una transacción
        // junto con el cambio de estado: o el ciclo inicia con sus alumnos, o no cambia nada.
        await _ciclos.PromoverAlumnosAsync(ciclo.Id, cancellationToken);

        await _ciclos.GuardarCambiosAsync(cancellationToken);

        return Unit.Value;
    }
}
