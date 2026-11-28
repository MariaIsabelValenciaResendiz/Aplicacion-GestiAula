using FluentValidation;

namespace GestiAula.Application.Features.RegistrarAsistencia;

/// <summary>Reglas del Command del pase de lista (FluentValidation).</summary>
public class RegistrarAsistenciaValidator : AbstractValidator<RegistrarAsistenciaCommand>
{
    public RegistrarAsistenciaValidator()
    {
        RuleFor(x => x.IdGrupo)
            .GreaterThan(0).WithMessage("Selecciona un grupo.");

        // No se pasa lista de días futuros.
        RuleFor(x => x.Fecha)
            .NotEmpty().WithMessage("Selecciona la fecha.")
            .Must(f => f.Date <= DateTime.Today).WithMessage("No se puede pasar lista de una fecha futura.");

        RuleFor(x => x.Registros)
            .NotEmpty().WithMessage("El grupo no tiene alumnos que registrar.");

        RuleForEach(x => x.Registros).ChildRules(r =>
        {
            r.RuleFor(y => y.IdAlumno).GreaterThan(0).WithMessage("Hay un alumno no válido.");
            r.RuleFor(y => y.Estado).IsInEnum().WithMessage("El estado de asistencia no es válido.");
        });

        RuleFor(x => x.Registros)
            .Must(lista => lista is null || lista.Select(r => r.IdAlumno).Distinct().Count() == lista.Count)
            .WithMessage("Hay alumnos repetidos en la lista.");
    }
}
