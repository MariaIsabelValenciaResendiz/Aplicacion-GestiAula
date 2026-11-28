using FluentValidation;
using FluentValidation.Results;
using GestiAula.Application.Common.Interfaces;
using GestiAula.Domain.Entities;
using GestiAula.Domain.Exceptions;
using MediatR;

namespace GestiAula.Application.Features.RegistrarTrabajo;

/// <summary>
/// Handler: registra una actividad o un examen con las calificaciones de los alumnos.
/// Reglas: la materia es de un grupo del profesor, los alumnos son de ese grupo
/// y el mismo trabajo no se registra dos veces.
/// </summary>
public class RegistrarTrabajoHandler : IRequestHandler<RegistrarTrabajoCommand, RegistrarTrabajoResult>
{
    private readonly IGrupoRepository _grupos;
    private readonly IAsignaturaRepository _asignaturas;
    private readonly IMatriculaRepository _matricula;
    private readonly ITrabajoRepository _trabajos;

    // .NET entrega los repositorios solos (inyección de dependencias).
    public RegistrarTrabajoHandler(
        IGrupoRepository grupos,
        IAsignaturaRepository asignaturas,
        IMatriculaRepository matricula,
        ITrabajoRepository trabajos)
    {
        _grupos = grupos;
        _asignaturas = asignaturas;
        _matricula = matricula;
        _trabajos = trabajos;
    }

    public async Task<RegistrarTrabajoResult> Handle(
        RegistrarTrabajoCommand request, CancellationToken cancellationToken)
    {
        // 1) La materia debe existir y su grupo debe ser del profesor (403 si no).
        var idGrupo = await _asignaturas.ObtenerIdGrupoAsync(request.IdAsignatura, cancellationToken);
        if (idGrupo is null || !await _grupos.PerteneceAProfesorAsync(idGrupo.Value, request.IdProfesor, cancellationToken))
            throw new ProhibidoException("Esa materia no pertenece a un grupo del profesor.");

        // 2) Todos los alumnos deben ser del grupo de la materia (400 si no).
        var alumnosDelGrupo = await _matricula.ListarIdsAlumnosAsync(idGrupo.Value, cancellationToken);
        if (request.Calificaciones.Any(c => !alumnosDelGrupo.Contains(c.IdAlumno)))
            throw new ValidationException(new[]
            {
                new ValidationFailure("calificaciones", "Hay alumnos que no pertenecen al grupo de la materia.")
            });

        // 3) El mismo trabajo (tipo, nombre y fecha) no se registra dos veces (409).
        var nombre = request.Nombre.Trim();
        var fecha = request.Fecha.Date;
        if (await _trabajos.ExisteAsync(request.IdAsignatura, request.Tipo, nombre, fecha, cancellationToken))
            throw new ConflictoException("Ya registraste un trabajo con ese nombre y fecha en esta materia.");

        // 4) Una fila de Trabajo por alumno, guardadas juntas.
        var filas = request.Calificaciones
            .Select(c => new Trabajo
            {
                Tipo = request.Tipo,
                Nombre = nombre,
                Fecha = fecha,
                Calificacion = c.Calificacion,
                IdAlumno = c.IdAlumno,
                IdAsignatura = request.IdAsignatura
            })
            .ToList();

        await _trabajos.AgregarVariosAsync(filas, cancellationToken);

        return new RegistrarTrabajoResult(filas.Count);
    }
}
