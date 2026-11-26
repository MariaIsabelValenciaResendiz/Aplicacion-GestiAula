namespace GestiAula.Application.Features.Alumnos.ObtenerDetalleAlumno;

/// <summary>Una actividad o examen calificado, con el nombre de su materia.</summary>
public record TrabajoAlumnoDto(string Asignatura, string Nombre, DateTime Fecha, decimal Calificacion);

/// <summary>Resumen de asistencias de un mes. "Etiqueta" viene como "agosto 2026".</summary>
public record AsistenciaMesDto(int Anio, int Mes, string Etiqueta, int Presentes, int Faltas, int Retardos);

/// <summary>Respuesta completa de un alumno en "Búsqueda de alumnos".</summary>
public record AlumnoDetalleDto(
    int IdAlumno,
    string Expediente,
    string Nombre,
    string Curp,
    string Direccion,
    DateTime FechaNacimiento,
    int NumeroLista,
    string Grupo,
    string? Ciclo,
    string? Profesor,
    IReadOnlyList<TrabajoAlumnoDto> Actividades,
    IReadOnlyList<TrabajoAlumnoDto> Examenes,
    IReadOnlyList<AsistenciaMesDto> AsistenciasPorMes);
