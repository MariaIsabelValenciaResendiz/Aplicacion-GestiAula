using MediatR;

namespace GestiAula.Application.Features.Auth.Login;

public record LoginCommand(string Usuario, string Contrasena) : IRequest<LoginResult>;