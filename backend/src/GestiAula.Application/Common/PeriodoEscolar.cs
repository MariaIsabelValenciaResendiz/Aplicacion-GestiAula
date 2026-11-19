namespace GestiAula.Application.Common;

/// <summary>
/// Reglas del ciclo escolar para filtrar por "Periodo" (bimestre).
/// SUPUESTO (pendiente de confirmar con el equipo): el ciclo va de agosto a julio y se
/// divide en 5 bimestres: 1 = ago-oct, 2 = nov-dic, 3 = ene-feb, 4 = mar-abr, 5 = may-jul.
/// Si el equipo define otras fechas, solo se cambia este archivo.
/// </summary>
public static class PeriodoEscolar
{
    /// <summary>
    /// Devuelve el rango de fechas del bimestre dentro del ciclo actual.
    /// "desde" se incluye y "hasta" NO se incluye. Sin bimestre (null) no hay filtro: todo el ciclo.
    /// </summary>
    public static (DateTime? Desde, DateTime? Hasta) Rango(int? bimestre, DateTime hoy)
    {
        if (bimestre is null)
            return (null, null);

        // Si estamos de agosto a diciembre el ciclo empezó este año; si no, el año pasado.
        var anioInicio = hoy.Month >= 8 ? hoy.Year : hoy.Year - 1;

        return bimestre.Value switch
        {
            1 => (new DateTime(anioInicio, 8, 1), new DateTime(anioInicio, 11, 1)),
            2 => (new DateTime(anioInicio, 11, 1), new DateTime(anioInicio + 1, 1, 1)),
            3 => (new DateTime(anioInicio + 1, 1, 1), new DateTime(anioInicio + 1, 3, 1)),
            4 => (new DateTime(anioInicio + 1, 3, 1), new DateTime(anioInicio + 1, 5, 1)),
            5 => (new DateTime(anioInicio + 1, 5, 1), new DateTime(anioInicio + 1, 8, 1)),
            _ => (null, null)
        };
    }

    /// <summary>Texto del periodo para mostrarlo en el reporte.</summary>
    public static string Nombre(int? bimestre) =>
        bimestre is null ? "Todo el ciclo" : $"Bimestre {bimestre}";
}
