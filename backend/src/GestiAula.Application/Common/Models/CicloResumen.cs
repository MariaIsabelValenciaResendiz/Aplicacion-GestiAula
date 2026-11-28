using GestiAula.Domain.Enums;

namespace GestiAula.Application.Common.Models;

/// <summary>Una fila de la lista de ciclos escolares.</summary>
public record CicloResumen(
    int Id,
    string Nombre,
    EstadoCiclo Estado,
    DateTime? FechaInicio,
    DateTime? FechaFin);