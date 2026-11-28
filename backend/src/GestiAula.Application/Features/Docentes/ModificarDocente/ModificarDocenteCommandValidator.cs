using FluentValidation;

namespace GestiAula.Application.Features.Docentes.ModificarDocente;

public class ModificarDocenteCommandValidator : AbstractValidator<ModificarDocenteCommand>
{
    public ModificarDocenteCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);

        RuleFor(x => x.Nombre).NotEmpty().MaximumLength(40);
        RuleFor(x => x.ApellidoPaterno).NotEmpty().MaximumLength(25);
        RuleFor(x => x.ApellidoMaterno).NotEmpty().MaximumLength(25);

        RuleFor(x => x.Curp)
            .NotEmpty()
            .Length(18).WithMessage("La CURP debe tener 18 caracteres.")
            .Matches("^[A-Za-z0-9]+$").WithMessage("La CURP solo puede tener letras y números.");

        RuleFor(x => x.FechaNacimiento)
            .Must(fecha => fecha.Date <= DateTime.Today.AddYears(-18))
            .WithMessage("El docente debe ser mayor de edad.");

        RuleFor(x => x.Correo).NotEmpty().EmailAddress().MaximumLength(45);
        RuleFor(x => x.Telefono1).NotEmpty().MaximumLength(16);
        RuleFor(x => x.Telefono2).MaximumLength(16);
    }
}