using GestiAula.Application.Common.Interfaces;
using GestiAula.Application.Features.ListarAsignaturasPorGrupo;
using GestiAula.Domain.Entities;
using GestiAula.Domain.Exceptions;
using MediatR;

namespace GestiAula.Application.Features.RegistrarAsignatura;

/// <summary>
/// Handler: aplica las reglas de negocio y guarda la asignatura.
/// 1) el grupo debe ser del profesor, 2) la materia no puede repetirse en el grupo.
/// </summary>
public class RegistrarAsignaturaHandler : IRequestHandler<RegistrarAsignaturaCommand, AsignaturaDto>
{
    private readonly IGrupoRepository _grupos;
    private readonly IAsignaturaRepository _asignaturas;

    // .NET entrega los repositorios solos (inyección de dependencias).
    public RegistrarAsignaturaHandler(IGrupoRepository grupos, IAsignaturaRepository asignaturas)
    {
        _grupos = grupos;
        _asignaturas = asignaturas;
    }

    public async Task<AsignaturaDto> Handle(
        RegistrarAsignaturaCommand request, CancellationToken cancellationToken)
    {
        // Regla 1: no se pueden crear materias en grupos de otro profesor (403).
        var esSuyo = await _grupos.PerteneceAProfesorAsync(
            request.IdGrupo, request.IdProfesor, cancellationToken);
        if (!esSuyo)
            throw new ProhibidoException("Ese grupo no pertenece al profesor.");

        // Regla 2: la misma materia no se repite en el grupo (409).
        var nombre = request.Nombre.Trim();
        if (await _asignaturas.ExisteNombreEnGrupoAsync(request.IdGrupo, nombre, cancellationToken))
            throw new ConflictoException("Ese grupo ya tiene una asignatura con ese nombre.");

        // Se arma la entidad del dominio con los datos ya validados.
        var nueva = new Asignatura
        {
            Nombre = nombre,
            IdGrupo = request.IdGrupo,
            PorcentajeActividades = request.PctActividades,
            PorcentajeExamenes = request.PctExamenes,
            PorcentajeAsistencia = request.PctAsistencia
        };

        var id = await _asignaturas.AgregarAsync(nueva, cancellationToken);

        // Se devuelve la asignatura creada para que la pantalla la agregue a su tabla.
        return new AsignaturaDto
        {
            IdAsig = id,
            Nombre = nueva.Nombre,
            PctActividades = nueva.PorcentajeActividades,
            PctExamenes = nueva.PorcentajeExamenes,
            PctAsistencia = nueva.PorcentajeAsistencia
        };
    }
}
