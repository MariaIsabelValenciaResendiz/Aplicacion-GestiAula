using GestiAula.Application.Common;
using GestiAula.Application.Common.Interfaces;
using GestiAula.Domain.Enums;
using GestiAula.Domain.Exceptions;
using MediatR;

namespace GestiAula.Application.Features.Grupos.ObtenerInformacionGrupo;

public class ObtenerInformacionGrupoQueryHandler
    : IRequestHandler<ObtenerInformacionGrupoQuery, InformacionGrupoDto>
{
    private const int TotalBimestres = 5;

    private readonly IInformacionGrupoRepository _informacion;

    public ObtenerInformacionGrupoQueryHandler(IInformacionGrupoRepository informacion)
    {
        _informacion = informacion;
    }

    public async Task<InformacionGrupoDto> Handle(
        ObtenerInformacionGrupoQuery request,
        CancellationToken cancellationToken)
    {
        var grupo = await _informacion.ObtenerGrupoAsync(request.GrupoId, cancellationToken)
            ?? throw new NoEncontradoException("No se encontró el grupo.");

        // El nombre del ciclo es "2026-2027": los primeros 4 caracteres son el año de inicio.
        if (grupo.Ciclo is null || grupo.Ciclo.Length < 4 || !int.TryParse(grupo.Ciclo[..4], out var anioInicio))
        {
            throw new ConflictoException("El grupo no pertenece a un ciclo escolar.");
        }

        // Rango de cada bimestre dentro del ciclo del grupo (no del año actual):
        // se pasa el 1 de agosto del año de inicio para que PeriodoEscolar tome ese ciclo.
        var referencia = new DateTime(anioInicio, 8, 1);
        var rangos = new List<(DateTime Desde, DateTime Hasta)>();

        for (var bimestre = 1; bimestre <= TotalBimestres; bimestre++)
        {
            var rango = PeriodoEscolar.Rango(bimestre, referencia);
            rangos.Add((rango.Desde!.Value, rango.Hasta!.Value));
        }

        var inicioCiclo = rangos[0].Desde;
        var finCiclo = rangos[^1].Hasta;

        var materias = await _informacion.ListarMateriasAsync(grupo.Id, cancellationToken);
        var alumnos = await _informacion.ListarAlumnosAsync(grupo.Id, cancellationToken);
        var trabajos = await _informacion.ListarTrabajosAsync(grupo.Id, inicioCiclo, finCiclo, cancellationToken);
        var asistencias = await _informacion.ListarAsistenciasAsync(grupo.Id, inicioCiclo, finCiclo, cancellationToken);

        var trabajosPorAlumnoYMateria = trabajos.ToLookup(t => (t.IdAlumno, t.IdAsignatura));
        var asistenciasPorAlumno = asistencias.ToLookup(a => a.IdAlumno);

        var filas = new List<AlumnoInformacionDto>();
        var numeroLista = 0;

        foreach (var alumno in alumnos)
        {
            numeroLista++;

            var asistenciasAlumno = asistenciasPorAlumno[alumno.IdAlumno].ToList();
            var calificaciones = new List<CalificacionMateriaDto>();

            foreach (var materia in materias)
            {
                var trabajosAlumno = trabajosPorAlumnoYMateria[(alumno.IdAlumno, materia.IdAsignatura)].ToList();
                var bimestres = new List<decimal?>();

                foreach (var (desde, hasta) in rangos)
                {
                    var trabajosBimestre = trabajosAlumno
                        .Where(t => t.Fecha >= desde && t.Fecha < hasta)
                        .ToList();

                    var estados = asistenciasAlumno
                        .Where(a => a.Fecha >= desde && a.Fecha < hasta)
                        .Select(a => a.Estado)
                        .ToList();

                    // Sin trabajos ni asistencias en el bimestre: no hay calificación que mostrar.
                    if (trabajosBimestre.Count == 0 && estados.Count == 0)
                    {
                        bimestres.Add(null);
                        continue;
                    }

                    var promedioActividades = CalculoCalificaciones.Promedio(
                        trabajosBimestre.Where(t => t.Tipo == TipoTrabajo.Actividad).Select(t => t.Calificacion));

                    var promedioExamenes = CalculoCalificaciones.Promedio(
                        trabajosBimestre.Where(t => t.Tipo == TipoTrabajo.Examen).Select(t => t.Calificacion));

                    var porcentajeAsistencia = CalculoCalificaciones.PorcentajeAsistencia(estados);

                    bimestres.Add(CalculoCalificaciones.CalificacionFinal(
                        promedioActividades,
                        promedioExamenes,
                        porcentajeAsistencia,
                        materia.PctActividades,
                        materia.PctExamenes,
                        materia.PctAsistencia));
                }

                calificaciones.Add(new CalificacionMateriaDto(materia.IdAsignatura, bimestres));
            }

            var nombre = string.Join(
                " ",
                new[] { alumno.Nombre, alumno.Apellido1, alumno.Apellido2 }
                    .Where(parte => !string.IsNullOrWhiteSpace(parte)));

            filas.Add(new AlumnoInformacionDto(alumno.IdAlumno, numeroLista, nombre, calificaciones));
        }

        return new InformacionGrupoDto(
            grupo.Id,
            $"{grupo.Grado}° {grupo.Nombre}",
            grupo.Ciclo,
            materias.Select(m => new MateriaInformacionDto(m.IdAsignatura, m.Nombre)).ToList(),
            filas);
    }
}
