namespace GestiAula.Application.Features.Grupos.ObtenerInformacionGrupo;

/// <summary>Una materia: encabezado de columna de la tabla.</summary>
public record MateriaInformacionDto(int IdAsignatura, string Nombre);

/// <summary>
/// Calificación final de una materia por bimestre. "Bimestres" siempre trae 5 valores
/// (el índice 0 es el bimestre 1); null significa "sin datos" y la pantalla muestra "—".
/// </summary>
public record CalificacionMateriaDto(int IdAsignatura, IReadOnlyList<decimal?> Bimestres);

/// <summary>Una fila de la tabla: un alumno. "Calificaciones" va en el mismo orden que las materias.</summary>
public record AlumnoInformacionDto(
    int IdAlumno,
    int NumeroLista,
    string Nombre,
    IReadOnlyList<CalificacionMateriaDto> Calificaciones);

/// <summary>Respuesta completa de la pantalla "Información de grupos".</summary>
public record InformacionGrupoDto(
    int GrupoId,
    string Grupo,
    string Ciclo,
    IReadOnlyList<MateriaInformacionDto> Materias,
    IReadOnlyList<AlumnoInformacionDto> Alumnos);
