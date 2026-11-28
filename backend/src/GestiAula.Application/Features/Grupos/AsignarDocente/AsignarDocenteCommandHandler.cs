using GestiAula.Application.Common.Interfaces;
using GestiAula.Domain.Enums;
using GestiAula.Domain.Exceptions;
using MediatR;

namespace GestiAula.Application.Features.Grupos.AsignarDocente;

public class AsignarDocenteCommandHandler : IRequestHandler<AsignarDocenteCommand, Unit>
{
    private readonly IGrupoCicloRepository _grupos;
    private readonly IDocenteRepository _docentes;

    public AsignarDocenteCommandHandler(IGrupoCicloRepository grupos, IDocenteRepository docentes)
    {
        _grupos = grupos;
        _docentes = docentes;
    }

    public async Task<Unit> Handle(AsignarDocenteCommand request, CancellationToken cancellationToken)
    {
        var grupo = await _grupos.ObtenerConCicloAsync(request.GrupoId, cancellationToken)
            ?? throw new NoEncontradoException("No se encontró el grupo.");

        if (grupo.CicloEscolar?.Estado == EstadoCiclo.Finalizado)
        {
            throw new ConflictoException("El ciclo de este grupo ya finalizó; no se puede cambiar su docente.");
        }

        var docente = await _docentes.ObtenerPorIdAsync(request.ProfesorId, cancellationToken)
            ?? throw new NoEncontradoException("No se encontró el docente.");

        if (!docente.Activo)
        {
            throw new ConflictoException("El docente está dado de baja y no se puede asignar.");
        }

        // Si el grupo ya tenía docente, se reemplaza por el nuevo.
        grupo.ProfesorId = docente.Id;

        await _grupos.GuardarCambiosAsync(cancellationToken);

        return Unit.Value;
    }
}