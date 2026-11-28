namespace GestiAula.Application.Features.Alumnos.BuscarAlumnos;

/// <summary>Un renglón de la lista de resultados: "Grupo" viene como "1° A".</summary>
public record AlumnoBusquedaDto(int IdAlumno, string Expediente, string Nombre, string Grupo, string? Ciclo);
