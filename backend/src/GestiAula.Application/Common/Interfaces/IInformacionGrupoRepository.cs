using GestiAula.Domain.Enums;

namespace GestiAula.Application.Common.Interfaces;

/// <summary>Grupo con el nombre de su ciclo (null si el grupo no tiene ciclo).</summary>
public record GrupoInformacionDato(int Id, string Nombre, string Grado, string? Ciclo);

/// <summary>Una materia del grupo con los pesos de su calificación final.</summary>
public record MateriaDato(int IdAsignatura, string Nombre, int PctActividades, int PctExamenes, int PctAsistencia);

public record AlumnoDato(int IdAlumno, string Nombre, string? Apellido1, string? Apellido2);

public record TrabajoGrupoDato(int IdAlumno, int IdAsignatura, TipoTrabajo Tipo, DateTime Fecha, decimal Calificacion);

public record AsistenciaFechaDato(int IdAlumno, DateTime Fecha, EstadoAsistencia Estado);

/// <summary>
/// Consultas de la pantalla "Información de grupos" del Director.
/// Solo LEE datos; los cálculos los hace el handler con CalculoCalificaciones.
/// </summary>
public interface IInformacionGrupoRepository
{
    Task<GrupoInformacionDato?> ObtenerGrupoAsync(int grupoId, CancellationToken cancellationToken);

    Task<IReadOnlyList<MateriaDato>> ListarMateriasAsync(int grupoId, CancellationToken cancellationToken);

    // Ordenados por apellido paterno, apellido materno y nombre.
    Task<IReadOnlyList<AlumnoDato>> ListarAlumnosAsync(int grupoId, CancellationToken cancellationToken);

    // Trabajos de todas las materias del grupo, con fecha en [desde, hasta).
    Task<IReadOnlyList<TrabajoGrupoDato>> ListarTrabajosAsync(
        int grupoId, DateTime desde, DateTime hasta, CancellationToken cancellationToken);

    // Asistencias de los alumnos del grupo, con fecha en [desde, hasta).
    Task<IReadOnlyList<AsistenciaFechaDato>> ListarAsistenciasAsync(
        int grupoId, DateTime desde, DateTime hasta, CancellationToken cancellationToken);
}