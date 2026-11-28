using FluentValidation;

namespace GestiAula.Application.Features.RegistrarAsignatura;

/// <summary>
/// Reglas del Command con FluentValidation. El ValidationBehavior las ejecuta
/// automáticamente antes de llegar al Handler; si algo falla, el middleware responde 400.
/// Los límites coinciden con la configuración de la tabla (nombre de máximo 40).
/// </summary>
public class RegistrarAsignaturaValidator : AbstractValidator<RegistrarAsignaturaCommand>
{
    public RegistrarAsignaturaValidator()
    {
        RuleFor(x => x.IdGrupo)
            .GreaterThan(0).WithMessage("Selecciona un grupo.");

        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("Escribe el nombre de la materia.")
            .MaximumLength(40).WithMessage("El nombre de la materia admite máximo 40 caracteres.");

        RuleFor(x => x.PctActividades)
            .InclusiveBetween(0, 100).WithMessage("El porcentaje de actividades debe estar entre 0 y 100.");

        RuleFor(x => x.PctExamenes)
            .InclusiveBetween(0, 100).WithMessage("El porcentaje de exámenes debe estar entre 0 y 100.");

        RuleFor(x => x.PctAsistencia)
            .InclusiveBetween(0, 100).WithMessage("El porcentaje de asistencia debe estar entre 0 y 100.");

        // Regla de negocio: los tres porcentajes deben sumar exactamente 100.
        RuleFor(x => x)
            .Must(x => x.PctActividades + x.PctExamenes + x.PctAsistencia == 100)
            .WithMessage("Los porcentajes deben sumar 100.");
    }
}
