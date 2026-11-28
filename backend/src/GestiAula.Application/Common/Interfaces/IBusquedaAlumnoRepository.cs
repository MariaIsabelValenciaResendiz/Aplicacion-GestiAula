using GestiAula.Domain.Enums;

namespace GestiAula.Application.Common.Interfaces;

/// <summary>Un alumno en la lista de resultados de la búsqueda, con su grupo y ciclo.</summary>
public record AlumnoBusquedaDato(
    int IdAlumno,
    string Expediente,
    string Nombre,
    string Apellido1,
    string Apellido2,
    string Grado,
    string GrupoNombre,
    string? Ciclo);

/// <summary>Datos personales de un alumno, con su grupo, ciclo y profesor titular.</summary>
public record AlumnoDetalleDato(
    int IdAlumno,
    string Expediente,
    string Nombre,
    string Apellido1,
    string Apellido2,
    string Curp,
    string Direccion,
    DateTime FechaNacimiento,
    int IdGrupo,
    string Grado,
    string GrupoNombre,
    string? Ciclo,
    string? Profesor);

/// <summary>Una actividad o examen calificado a un alumno, con el nombre de su materia.</summary>
public record TrabajoAlumnoDato(string Asignatura, TipoTrabajo Tipo, string Nombre, DateTime Fecha, decimal Calificacion);

/// <summary>
/// Consultas de la pantalla "Búsqueda de alumnos" del Director.
/// Solo LEE datos; el armado de la respuesta lo hace cada handler.
/// </summary>
public interface IBusquedaAlumnoRepository
{
    // Cada término debe aparecer en el nombre, algún apellido o el expediente del alumno.
    Task<IReadOnlyList<AlumnoBusquedaDato>> BuscarAsync(
        IReadOnlyList<string> terminos, int limite, CancellationToken cancellationToken);

    Task<AlumnoDetalleDato?> ObtenerDetalleAsync(int alumnoId, CancellationToken cancellationToken);

    // Más recientes primero.
    Task<IReadOnlyList<TrabajoAlumnoDato>> ListarTrabajosAsync(int alumnoId, CancellationToken cancellationToken);

    Task<IReadOnlyList<AsistenciaFechaDato>> ListarAsistenciasAsync(int alumnoId, CancellationToken cancellationToken);
}
