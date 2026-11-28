using GestiAula.Application.Common.Models;
using GestiAula.Domain.Enums;
using MediatR;

namespace GestiAula.Application.Features.Ciclos.ListarCiclos;

public record ListarCiclosQuery(string? Busqueda, EstadoCiclo? Estado)
    : IRequest<IReadOnlyList<CicloResumen>>;