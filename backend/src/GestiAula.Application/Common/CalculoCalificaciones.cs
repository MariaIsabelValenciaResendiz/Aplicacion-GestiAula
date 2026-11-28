using GestiAula.Domain.Enums;

namespace GestiAula.Application.Common;

/// <summary>
/// Reglas de cálculo de calificaciones, las mismas del reporte del profesor:
/// promedio (2 decimales), % de asistencia (1 decimal) y calificación final (1 decimal).
/// Son funciones puras: reciben datos y devuelven un resultado, sin leer la base de datos.
/// </summary>
public static class CalculoCalificaciones
{
    /// <summary>Promedio de las notas que existen (2 decimales), o null si no hay ninguna.</summary>
    public static decimal? Promedio(IEnumerable<decimal> notas)
    {
        var lista = notas.ToList();

        return lista.Count == 0
            ? null
            : Math.Round(lista.Average(), 2, MidpointRounding.AwayFromZero);
    }

    /// <summary>
    /// Porcentaje de asistencia (1 decimal): Presente y Retardo cuentan como asistencia, Falta no.
    /// Sin registros devuelve null.
    /// </summary>
    public static decimal? PorcentajeAsistencia(IReadOnlyCollection<EstadoAsistencia> estados)
    {
        if (estados.Count == 0)
        {
            return null;
        }

        var asistencias = estados.Count(e => e != EstadoAsistencia.Falta);

        return Math.Round(asistencias * 100m / estados.Count, 1, MidpointRounding.AwayFromZero);
    }

    /// <summary>
    /// Calificación final = cada parte por su peso (% de la materia). Lo que no tiene datos cuenta como 0.
    /// La asistencia pasa de porcentaje (0-100) a escala 0-10.
    /// </summary>
    public static decimal CalificacionFinal(
        decimal? promedioActividades,
        decimal? promedioExamenes,
        decimal? porcentajeAsistencia,
        int pesoActividades,
        int pesoExamenes,
        int pesoAsistencia)
    {
        return Math.Round(
            (promedioActividades ?? 0m) * pesoActividades / 100m
            + (promedioExamenes ?? 0m) * pesoExamenes / 100m
            + ((porcentajeAsistencia ?? 0m) / 10m) * pesoAsistencia / 100m,
            1,
            MidpointRounding.AwayFromZero);
    }
}