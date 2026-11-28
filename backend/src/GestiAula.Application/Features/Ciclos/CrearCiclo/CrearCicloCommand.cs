using GestiAula.Application.Common.Models;
using MediatR;

namespace GestiAula.Application.Features.Ciclos.CrearCiclo;

public record CrearCicloCommand(
    string Nombre,
    DateTime FechaInicio,
    DateTime FechaFin,
    string? Descripcion,
    bool CopiarGruposDelCicloAnterior) : IRequest<CicloCreado>;