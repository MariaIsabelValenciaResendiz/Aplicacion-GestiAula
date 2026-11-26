using GestiAula.Domain.Enums;

namespace GestiAula.Application.Common.Models;

/// <summary>Datos completos de un ciclo escolar, para la pantalla de detalle.</summary>
public record CicloDetalle(
    int Id,
    string Nombre,
    EstadoCiclo Estado,
    DateTime? FechaInicio,
    DateTime? FechaFin,
    string? Descripcion);