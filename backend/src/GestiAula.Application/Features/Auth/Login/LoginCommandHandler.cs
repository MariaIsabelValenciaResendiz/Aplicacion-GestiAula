using GestiAula.Application.Common.Interfaces;
using GestiAula.Domain.Exceptions;
using MediatR;

namespace GestiAula.Application.Features.Auth.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, LoginResult>
{
    private readonly IAuthRepository _authRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IGeneradorToken _generadorToken;

    public LoginCommandHandler(
        IAuthRepository authRepository,
        IPasswordHasher passwordHasher,
        IGeneradorToken generadorToken)
    {
        _authRepository = authRepository;
        _passwordHasher = passwordHasher;
        _generadorToken = generadorToken;
    }

    public async Task<LoginResult> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var cuenta = await _authRepository.BuscarCuentaPorUsuarioAsync(request.Usuario);

        if (cuenta is null || !_passwordHasher.Verify(request.Contrasena, cuenta.HashContrasena))
        {
            throw new CredencialesInvalidasException();
        }

        var token = _generadorToken.Generar(cuenta.Id, cuenta.Nombre, cuenta.Rol);

        return new LoginResult(cuenta.Id, cuenta.Nombre, cuenta.Rol, token);
    }
}