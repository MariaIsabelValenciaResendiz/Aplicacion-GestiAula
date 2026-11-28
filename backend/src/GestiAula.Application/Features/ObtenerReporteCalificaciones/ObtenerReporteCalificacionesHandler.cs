using GestiAula.Application.Common;
using GestiAula.Application.Common.Interfaces;
using GestiAula.Domain.Enums;
using GestiAula.Domain.Exceptions;
using MediatR;

namespace GestiAula.Application.Features.ObtenerReporteCalificaciones;

/// <summary>
/// Handler: arma el reporte de calificaciones de una materia.
/// Los repositorios solo entregan datos; aquí viven las reglas de cálculo:
///   promedio de actividades, promedio de exámenes, % de asistencia
///   y calificación final = suma de cada parte por su peso (% de la materia).
/// </summary>
public class ObtenerReporteCalificacionesHandler
    : IRequestHandler<ObtenerReporteCalificacionesQuery, ReporteCalificacionesDto>
{
    // Calificación mínima para aprobar (supuesto: 6, como en primaria).
    private const decimal MinimaAprobatoria = 6m;

    private readonly IGrupoRepository _grupos;
    private readonly IAsignaturaRepository _asignaturas;
    private readonly IAlumnoRepository _alumnos;
    private readonly ICalificacionesRepository _calificaciones;

    // .NET entrega los repositorios solos (inyección de dependencias).
    public ObtenerReporteCalificacionesHandler(
        IGrupoRepository grupos,
        IAsignaturaRepository asignaturas,
        IAlumnoRepository alumnos,
        ICalificacionesRepository calificaciones)
    {
        _grupos = grupos;
        _asignaturas = asignaturas;
        _alumnos = alumnos;
        _calificaciones = calificaciones;
    }

    public async Task<ReporteCalificacionesDto> Handle(
        ObtenerReporteCalificacionesQuery request, CancellationToken cancellationToken)
    {
        // 1) La materia debe ser de un grupo del profesor (403 si no).
        var idGrupo = await _asignaturas.ObtenerIdGrupoAsync(request.IdAsignatura, cancellationToken);
        if (idGrupo is null || !await _grupos.PerteneceAProfesorAsync(idGrupo.Value, request.IdProfesor, cancellationToken))
            throw new ProhibidoException("Esa materia no pertenece a un grupo del profesor.");

        var asignatura = await _calificaciones.ObtenerAsignaturaAsync(request.IdAsignatura, cancellationToken)
            ?? throw new ProhibidoException("Esa materia no pertenece a un grupo del profesor.");

        // 2) Lee los datos crudos del periodo elegido.
        var (desde, hasta) = PeriodoEscolar.Rango(request.Bimestre, DateTime.Today);
        var alumnos = await _alumnos.ListarPorGrupoAsync(idGrupo.Value, cancellationToken);
        var trabajos = await _calificaciones.ListarTrabajosAsync(request.IdAsignatura, desde, hasta, cancellationToken);
        var asistencias = await _calificaciones.ListarAsistenciasAsync(idGrupo.Value, desde, hasta, cancellationToken);

        // 3) Columnas de la tabla: cada actividad / examen distinto (nombre + fecha), por fecha.
        var columnasAct = Columnas(trabajos, TipoTrabajo.Actividad);
        var columnasEx = Columnas(trabajos, TipoTrabajo.Examen);

        var trabajosPorAlumno = trabajos.ToLookup(t => t.IdAlumno);
        var asistenciasPorAlumno = asistencias.ToLookup(a => a.IdAlumno);

        // 4) Una fila por alumno con sus cálculos.
        var filas = new List<FilaCalificacionesDto>();
        foreach (var alumno in alumnos)
        {
            var susTrabajos = trabajosPorAlumno[alumno.IdAlumno].ToList();
            var notasAct = Notas(susTrabajos, TipoTrabajo.Actividad, columnasAct);
            var notasEx = Notas(susTrabajos, TipoTrabajo.Examen, columnasEx);

            var promAct = Promedio(notasAct);
            var promEx = Promedio(notasEx);

            // Asistencia: Presente y Retardo cuentan como asistencia; Falta no.
            var registros = asistenciasPorAlumno[alumno.IdAlumno].ToList();
            decimal? pctAsistencia = registros.Count == 0
                ? null
                : Math.Round(registros.Count(r => r.Estado != EstadoAsistencia.Falta) * 100m / registros.Count,
                             1, MidpointRounding.AwayFromZero);

            // Calificación final: lo que no tiene datos aún cuenta como 0.
            // La asistencia pasa de porcentaje (0-100) a escala 0-10.
            var final = Math.Round(
                (promAct ?? 0m) * asignatura.PctActividades / 100m
                + (promEx ?? 0m) * asignatura.PctExamenes / 100m
                + ((pctAsistencia ?? 0m) / 10m) * asignatura.PctAsistencia / 100m,
                1, MidpointRounding.AwayFromZero);

            filas.Add(new FilaCalificacionesDto(
                alumno.IdAlumno, alumno.NumeroLista, $"{alumno.Nombre} {alumno.Apellido1}",
                notasAct, notasEx, promAct, promEx, pctAsistencia, final, final >= MinimaAprobatoria));
        }

        // 5) Tarjetas de resumen del grupo.
        var pctsAsistencia = filas.Where(f => f.PorcentajeAsistencia.HasValue)
                                  .Select(f => f.PorcentajeAsistencia!.Value).ToList();
        var resumen = new ResumenCalificacionesDto(
            PromedioGrupal: filas.Count == 0 ? null : Math.Round(filas.Average(f => f.CalificacionFinal), 1, MidpointRounding.AwayFromZero),
            MejorPromedio: filas.Count == 0 ? null : filas.Max(f => f.CalificacionFinal),
            AlumnosAprobados: filas.Count(f => f.Aprobado),
            TotalAlumnos: filas.Count,
            AsistenciaPromedio: pctsAsistencia.Count == 0 ? null : Math.Round(pctsAsistencia.Average(), 1, MidpointRounding.AwayFromZero));

        return new ReporteCalificacionesDto(
            asignatura.Nombre, PeriodoEscolar.Nombre(request.Bimestre),
            asignatura.PctActividades, asignatura.PctExamenes, asignatura.PctAsistencia,
            columnasAct, columnasEx, filas, resumen);
    }

    /// <summary>Lista las actividades (o exámenes) distintas, ordenadas por fecha y nombre.</summary>
    private static List<ColumnaTrabajoDto> Columnas(IReadOnlyList<TrabajoCalificadoDato> trabajos, TipoTrabajo tipo) =>
        trabajos.Where(t => t.Tipo == tipo)
                .Select(t => new { Fecha = t.Fecha.Date, t.Nombre })
                .Distinct()
                .OrderBy(c => c.Fecha).ThenBy(c => c.Nombre)
                .Select(c => new ColumnaTrabajoDto(c.Nombre, c.Fecha.ToString("yyyy-MM-dd")))
                .ToList();

    /// <summary>Nota del alumno en cada columna, en el mismo orden (null si no tiene).</summary>
    private static List<decimal?> Notas(
        List<TrabajoCalificadoDato> susTrabajos, TipoTrabajo tipo, List<ColumnaTrabajoDto> columnas) =>
        columnas.Select(c => (decimal?)susTrabajos
                    .Where(t => t.Tipo == tipo && t.Nombre == c.Nombre && t.Fecha.ToString("yyyy-MM-dd") == c.Fecha)
                    .Select(t => (decimal?)t.Calificacion)
                    .FirstOrDefault())
                .ToList();

    /// <summary>Promedio de las notas que existen (2 decimales), o null si no hay ninguna.</summary>
    private static decimal? Promedio(List<decimal?> notas)
    {
        var validas = notas.Where(n => n.HasValue).Select(n => n!.Value).ToList();
        return validas.Count == 0 ? null : Math.Round(validas.Average(), 2, MidpointRounding.AwayFromZero);
    }
}
