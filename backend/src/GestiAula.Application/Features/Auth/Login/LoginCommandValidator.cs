using FluentValidation;

namespace GestiAula.Application.Features.Auth.Login;

public class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Usuario)
            .NotEmpty().WithMessage("Escribe tu usuario.");

        RuleFor(x => x.Contrasena)
            .NotEmpty().WithMessage("Escribe tu contraseña.");
    }
}