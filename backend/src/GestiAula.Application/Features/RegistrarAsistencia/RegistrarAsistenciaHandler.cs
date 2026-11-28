using FluentValidation;
using FluentValidation.Results;
using GestiAula.Application.Common.Interfaces;
using GestiAula.Domain.Entities;
using GestiAula.Domain.Exceptions;
using MediatR;

namespace GestiAula.Application.Features.RegistrarAsistencia;

/// <summary>
/// Handler: guarda el pase de lista de un grupo en una fecha.
/// Reglas: el grupo es del profesor y todos los alumnos son de ese grupo.
/// Si ya se había pasado lista ese día, se actualizan los estados (no se duplican).
/// </summary>
public class RegistrarAsistenciaHandler : IRequestHandler<RegistrarAsistenciaCommand, RegistrarAsistenciaResult>
{
    private readonly IGrupoRepository _grupos;
    private readonly IMatriculaRepository _matricula;
    private readonly IAsistenciaRepository _asistencias;

    // .NET entrega los repositorios solos (inyección de dependencias).
    public RegistrarAsistenciaHandler(
        IGrupoRepository grupos,
        IMatriculaRepository matricula,
        IAsistenciaRepository asistencias)
    {
        _grupos = grupos;
        _matricula = matricula;
        _asistencias = asistencias;
    }

    public async Task<RegistrarAsistenciaResult> Handle(
        RegistrarAsistenciaCommand request, CancellationToken cancellationToken)
    {
        // 1) El grupo debe ser del profesor (403 si no).
        if (!await _grupos.PerteneceAProfesorAsync(request.IdGrupo, request.IdProfesor, cancellationToken))
            throw new ProhibidoException("Ese grupo no pertenece al profesor.");

        // 2) Todos los alumnos deben ser del grupo (400 si no).
        var alumnosDelGrupo = await _matricula.ListarIdsAlumnosAsync(request.IdGrupo, cancellationToken);
        if (request.Registros.Any(r => !alumnosDelGrupo.Contains(r.IdAlumno)))
            throw new ValidationException(new[]
            {
                new ValidationFailure("registros", "Hay alumnos que no pertenecen al grupo.")
            });

        // 3) Una fila de Asistencia por alumno; el repositorio crea o actualiza según el caso.
        var fecha = request.Fecha.Date;
        var filas = request.Registros
            .Select(r => new Asistencia { Fecha = fecha, Estado = r.Estado, IdAlumno = r.IdAlumno })
            .ToList();

        await _asistencias.GuardarAsync(fecha, filas, cancellationToken);

        return new RegistrarAsistenciaResult(filas.Count);
    }
}
