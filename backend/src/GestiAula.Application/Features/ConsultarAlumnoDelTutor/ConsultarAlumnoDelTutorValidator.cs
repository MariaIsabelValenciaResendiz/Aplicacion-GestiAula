using FluentValidation;

namespace GestiAula.Application.Features.ConsultarAlumnoDelTutor;

/// <summary>
/// Valida el campo de la Query antes de que llegue al Handler.
/// Se registra solo; no hay que agregarlo a Program.cs.
/// </summary>
public class ConsultarAlumnoDelTutorValidator : AbstractValidator<ConsultarAlumnoDelTutorQuery>
{
    public ConsultarAlumnoDelTutorValidator()
    {
        RuleFor(x => x.IdAlumno)
            .GreaterThan(0)
            .WithMessage("El identificador del alumno no es válido.");
    }
}
