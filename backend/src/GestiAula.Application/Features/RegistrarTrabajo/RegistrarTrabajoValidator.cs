using FluentValidation;

namespace GestiAula.Application.Features.RegistrarTrabajo;

/// <summary>Reglas del Command de registrar un trabajo (FluentValidation).</summary>
public class RegistrarTrabajoValidator : AbstractValidator<RegistrarTrabajoCommand>
{
    public RegistrarTrabajoValidator()
    {
        RuleFor(x => x.Tipo)
            .IsInEnum().WithMessage("El tipo de trabajo no es válido.");

        RuleFor(x => x.IdAsignatura)
            .GreaterThan(0).WithMessage("Selecciona una materia.");

        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("Escribe el nombre.")
            .MaximumLength(40).WithMessage("El nombre admite máximo 40 caracteres.");

        RuleFor(x => x.Fecha)
            .NotEmpty().WithMessage("Selecciona la fecha.");

        RuleFor(x => x.Calificaciones)
            .NotEmpty().WithMessage("Captura la calificación de al menos un alumno.");

        // Cada calificación debe ser de un alumno válido y estar entre 0 y 10.
        RuleForEach(x => x.Calificaciones).ChildRules(c =>
        {
            c.RuleFor(y => y.IdAlumno).GreaterThan(0).WithMessage("Hay un alumno no válido.");
            c.RuleFor(y => y.Calificacion)
                .InclusiveBetween(0m, 10m).WithMessage("Las calificaciones deben estar entre 0 y 10.");
        });

        // Un alumno no puede aparecer dos veces en el mismo trabajo.
        RuleFor(x => x.Calificaciones)
            .Must(lista => lista is null || lista.Select(c => c.IdAlumno).Distinct().Count() == lista.Count)
            .WithMessage("Hay alumnos repetidos en la lista.");
    }
}
