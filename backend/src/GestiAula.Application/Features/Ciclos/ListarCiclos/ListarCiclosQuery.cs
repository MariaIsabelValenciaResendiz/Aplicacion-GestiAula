using GestiAula.Application.Common.Models;
using MediatR;

namespace GestiAula.Application.Features.Ciclos.ListarCiclos;

public record ListarCiclosQuery : IRequest<IReadOnlyList<CicloEscolarResumen>>;