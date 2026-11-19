using FluentValidation;

namespace GestiAula.Application.Features.ObtenerReporteCalificaciones;

/// <summary>Reglas de la consulta del reporte (FluentValidation).</summary>
public class ObtenerReporteCalificacionesValidator : AbstractValidator<ObtenerReporteCalificacionesQuery>
{
    public ObtenerReporteCalificacionesValidator()
    {
        RuleFor(x => x.IdAsignatura)
            .GreaterThan(0).WithMessage("Selecciona una materia.");

        // Bimestre es opcional; si viene debe ser de 1 a 5.
        RuleFor(x => x.Bimestre)
            .InclusiveBetween(1, 5).When(x => x.Bimestre.HasValue)
            .WithMessage("El periodo debe ser un bimestre de 1 a 5.");
    }
}
