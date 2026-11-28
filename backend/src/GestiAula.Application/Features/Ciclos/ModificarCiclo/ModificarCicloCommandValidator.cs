using FluentValidation;

namespace GestiAula.Application.Features.Ciclos.ModificarCiclo;

public class ModificarCicloCommandValidator : AbstractValidator<ModificarCicloCommand>
{
    public ModificarCicloCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);

        RuleFor(x => x.FechaInicio).NotEmpty();

        RuleFor(x => x.FechaFin)
            .NotEmpty()
            .GreaterThan(x => x.FechaInicio).WithMessage("La fecha de fin debe ser posterior a la de inicio.");

        RuleFor(x => x.Descripcion).MaximumLength(300);
    }
}