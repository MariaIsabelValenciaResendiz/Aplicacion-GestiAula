using MediatR;

namespace GestiAula.Application.Features.Ciclos.IniciarCiclo;

public record IniciarCicloCommand(int Id) : IRequest<Unit>;