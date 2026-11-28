using FluentValidation;

namespace GestiAula.Application.Features.Grupos.AsignarDocente;

public class AsignarDocenteCommandValidator : AbstractValidator<AsignarDocenteCommand>
{
    public AsignarDocenteCommandValidator()
    {
        RuleFor(x => x.GrupoId).GreaterThan(0);
        RuleFor(x => x.ProfesorId).GreaterThan(0).WithMessage("Selecciona un docente.");
    }
}