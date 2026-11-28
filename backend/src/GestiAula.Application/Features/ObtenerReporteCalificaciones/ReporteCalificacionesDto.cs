namespace GestiAula.Application.Features.ObtenerReporteCalificaciones;

/// <summary>Encabezado de una columna de la tabla: una actividad o un examen (fecha como yyyy-MM-dd).</summary>
public record ColumnaTrabajoDto(string Nombre, string Fecha);

/// <summary>
/// Una fila de la tabla: un alumno con sus notas, promedios, asistencia y calificación final.
/// NotasActividades/NotasExamenes van en el mismo orden que las columnas del reporte;
/// null significa "sin calificación".
/// </summary>
public record FilaCalificacionesDto(
    int IdAlumno,
    int NumeroLista,
    string Nombre,
    IReadOnlyList<decimal?> NotasActividades,
    IReadOnlyList<decimal?> NotasExamenes,
    decimal? PromedioActividades,
    decimal? PromedioExamenes,
    decimal? PorcentajeAsistencia,
    decimal CalificacionFinal,
    bool Aprobado);

/// <summary>Las cuatro tarjetas de resumen de la pantalla.</summary>
public record ResumenCalificacionesDto(
    decimal? PromedioGrupal,
    decimal? MejorPromedio,
    int AlumnosAprobados,
    int TotalAlumnos,
    decimal? AsistenciaPromedio);

/// <summary>Respuesta completa del reporte de calificaciones.</summary>
public record ReporteCalificacionesDto(
    string Materia,
    string Periodo,
    int PctActividades,
    int PctExamenes,
    int PctAsistencia,
    IReadOnlyList<ColumnaTrabajoDto> Actividades,
    IReadOnlyList<ColumnaTrabajoDto> Examenes,
    IReadOnlyList<FilaCalificacionesDto> Filas,
    ResumenCalificacionesDto Resumen);
