using FluentValidation;
using FluentValidation.Results;
using GestiAula.Application.Common.Interfaces;
using GestiAula.Domain.Exceptions;
using MediatR;

namespace GestiAula.Application.Features.Docentes.ModificarDocente;

public class ModificarDocenteCommandHandler : IRequestHandler<ModificarDocenteCommand, Unit>
{
    private readonly IDocenteRepository _docentes;

    public ModificarDocenteCommandHandler(IDocenteRepository docentes)
    {
        _docentes = docentes;
    }

    public async Task<Unit> Handle(
        ModificarDocenteCommand request,
        CancellationToken cancellationToken)
    {
        var docente = await _docentes.ObtenerPorIdAsync(request.Id, cancellationToken)
            ?? throw new NoEncontradoException("No se encontró el docente.");

        var curp = request.Curp.Trim().ToUpperInvariant();

        if (await _docentes.ExisteCurpEnOtroDocenteAsync(curp, request.Id, cancellationToken))
        {
            throw new ValidationException(new[]
            {
                new ValidationFailure(nameof(request.Curp), "Ya existe otro docente con esa CURP.")
            });
        }

        docente.Nombre = request.Nombre.Trim();
        docente.ApellidoPaterno = request.ApellidoPaterno.Trim();
        docente.ApellidoMaterno = request.ApellidoMaterno.Trim();
        docente.Curp = curp;
        docente.FechaNacimiento = request.FechaNacimiento.Date;
        docente.Correo = request.Correo.Trim();
        docente.Telefono1 = request.Telefono1.Trim();
        docente.Telefono2 = string.IsNullOrWhiteSpace(request.Telefono2)
            ? null
            : request.Telefono2.Trim();

        await _docentes.GuardarCambiosAsync(cancellationToken);

        return Unit.Value;
    }
}