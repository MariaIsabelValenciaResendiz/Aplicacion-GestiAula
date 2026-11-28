using MediatR;

namespace GestiAula.Application.Features.Ciclos.FinalizarCiclo;

public record FinalizarCicloCommand(int Id) : IRequest<Unit>;