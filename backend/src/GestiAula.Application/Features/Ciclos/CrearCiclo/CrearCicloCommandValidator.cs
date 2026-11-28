using FluentValidation;

namespace GestiAula.Application.Features.Ciclos.CrearCiclo;

public class CrearCicloCommandValidator : AbstractValidator<CrearCicloCommand>
{
    public CrearCicloCommandValidator()
    {
        RuleFor(x => x.Nombre)
            .NotEmpty()
            .Matches(@"^\d{4}-\d{4}$").WithMessage("El nombre del ciclo debe tener el formato 2026-2027.")
            .Must(SonAniosConsecutivos).WithMessage("El segundo año debe ser el siguiente al primero (por ejemplo 2026-2027).");

        RuleFor(x => x.FechaInicio).NotEmpty();

        RuleFor(x => x.FechaFin)
            .NotEmpty()
            .GreaterThan(x => x.FechaInicio).WithMessage("La fecha de fin debe ser posterior a la de inicio.");

        RuleFor(x => x.Descripcion).MaximumLength(300);
    }

    private static bool SonAniosConsecutivos(string nombre)
    {
        var partes = nombre.Split('-');

        return partes.Length == 2
            && int.TryParse(partes[0], out var primero)
            && int.TryParse(partes[1], out var segundo)
            && segundo == primero + 1;
    }
}