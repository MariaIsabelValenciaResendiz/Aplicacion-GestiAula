using GestiAula.Application.Common.Interfaces;
using GestiAula.Domain.Exceptions;
using MediatR;

namespace GestiAula.Application.Features.Docentes.BajaDocente;

public class BajaDocenteCommandHandler : IRequestHandler<BajaDocenteCommand, Unit>
{
    private readonly IDocenteRepository _docentes;

    public BajaDocenteCommandHandler(IDocenteRepository docentes)
    {
        _docentes = docentes;
    }

    public async Task<Unit> Handle(BajaDocenteCommand request, CancellationToken cancellationToken)
    {
        var docente = await _docentes.ObtenerPorIdAsync(request.Id, cancellationToken)
            ?? throw new NoEncontradoException("No se encontró el docente.");

        if (!docente.Activo)
        {
            throw new ConflictoException("El docente ya está dado de baja.");
        }

        // Baja lógica: no se borra, para conservar su historial.
        docente.Activo = false;

        await _docentes.GuardarCambiosAsync(cancellationToken);

        return Unit.Value;
    }
}