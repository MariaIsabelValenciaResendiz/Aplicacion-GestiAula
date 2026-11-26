namespace GestiAula.Application.Common.Models;

/// <summary>Un grupo de un ciclo, con su docente (si tiene) y su total de alumnos.</summary>
public record GrupoCicloResumen(
    int Id,
    string Nombre,
    string Grado,
    int? ProfesorId,
    string? Profesor,
    int TotalAlumnos);