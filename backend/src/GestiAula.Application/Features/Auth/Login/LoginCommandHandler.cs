using GestiAula.Application.Common.Interfaces;
using GestiAula.Domain.Exceptions;
using MediatR;

namespace GestiAula.Application.Features.Auth.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, LoginResult>
{
    private readonly IAuthRepository _authRepository;
    private readonly IPasswordHasher _passwordHasher;

    public LoginCommandHandler(IAuthRepository authRepository, IPasswordHasher passwordHasher)
    {
        _authRepository = authRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<LoginResult> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var cuenta = await _authRepository.BuscarCuentaPorUsuarioAsync(request.Usuario);

        if (cuenta is null || !_passwordHasher.Verify(request.Contrasena, cuenta.HashContrasena))
        {
            throw new CredencialesInvalidasException();
        }

        return new LoginResult(cuenta.Id, cuenta.Nombre, cuenta.Rol);
    }
}