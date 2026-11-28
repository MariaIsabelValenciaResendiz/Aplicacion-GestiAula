using GestiAula.Application.Features.ListarAsignaturasPorGrupo;
using GestiAula.Domain.Enums;

namespace GestiAula.Application.Common.Interfaces;

/// <summary>Una calificación de un alumno en un trabajo (dato crudo leído de la base).</summary>
public record TrabajoCalificadoDato(int IdAlumno, TipoTrabajo Tipo, string Nombre, DateTime Fecha, decimal Calificacion);

/// <summary>Un registro de asistencia de un alumno en un día (dato crudo leído de la base).</summary>
public record AsistenciaDato(int IdAlumno, EstadoAsistencia Estado);

/// <summary>
/// Contrato (Application) de las consultas que necesita el reporte de calificaciones.
/// Solo LEE datos; los cálculos (promedios, calificación final) los hace el Handler.
/// Lo implementa Infrastructure con Entity Framework.
/// </summary>
public interface ICalificacionesRepository
{
    /// <summary>Datos de la materia (nombre y porcentajes), o null si no existe.</summary>
    Task<AsignaturaDto?> ObtenerAsignaturaAsync(int idAsignatura, CancellationToken ct);

    /// <summary>Calificaciones de la materia en el rango de fechas (null = sin límite).</summary>
    Task<IReadOnlyList<TrabajoCalificadoDato>> ListarTrabajosAsync(
        int idAsignatura, DateTime? desde, DateTime? hasta, CancellationToken ct);

    /// <summary>Asistencias de los alumnos del grupo en el rango de fechas (null = sin límite).</summary>
    Task<IReadOnlyList<AsistenciaDato>> ListarAsistenciasAsync(
        int idGrupo, DateTime? desde, DateTime? hasta, CancellationToken ct);
}
