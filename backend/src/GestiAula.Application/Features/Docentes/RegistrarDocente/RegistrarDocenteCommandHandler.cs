using FluentValidation;
using FluentValidation.Results;
using GestiAula.Application.Common.Interfaces;
using GestiAula.Application.Common.Models;
using GestiAula.Domain.Entities;
using MediatR;

namespace GestiAula.Application.Features.Docentes.RegistrarDocente;

public class RegistrarDocenteCommandHandler : IRequestHandler<RegistrarDocenteCommand, DocenteRegistrado>
{
    private readonly IDocenteRepository _docentes;
    private readonly IPasswordHasher _hasher;
    private readonly IUsuarioActual _usuarioActual;

    public RegistrarDocenteCommandHandler(
        IDocenteRepository docentes,
        IPasswordHasher hasher,
        IUsuarioActual usuarioActual)
    {
        _docentes = docentes;
        _hasher = hasher;
        _usuarioActual = usuarioActual;
    }

    public async Task<DocenteRegistrado> Handle(
        RegistrarDocenteCommand request,
        CancellationToken cancellationToken)
    {
        var curp = request.Curp.Trim().ToUpperInvariant();

        if (await _docentes.ExisteCurpAsync(curp, cancellationToken))
        {
            throw new ValidationException(new[]
            {
                new ValidationFailure(nameof(request.Curp), "Ya existe un docente con esa CURP.")
            });
        }

        var expediente = await _docentes.GenerarExpedienteAsync(cancellationToken);

        var telefono2 = string.IsNullOrWhiteSpace(request.Telefono2)
            ? null
            : request.Telefono2.Trim();

        var docente = new Profesor
        {
            Expediente = expediente,
            Nombre = request.Nombre.Trim(),
            ApellidoPaterno = request.ApellidoPaterno.Trim(),
            ApellidoMaterno = request.ApellidoMaterno.Trim(),
            Curp = curp,
            FechaNacimiento = request.FechaNacimiento.Date,
            Correo = request.Correo.Trim(),
            Telefono1 = request.Telefono1.Trim(),
            Telefono2 = telefono2,
            // El docente inicia sesión con su expediente.
            NombreUsuario = expediente,
            HashContrasena = _hasher.Hash(request.Contrasena),
            Activo = true,
            // El Director que hace la petición es quien lo registra.
            DirectorId = _usuarioActual.Id
        };

        var id = await _docentes.AgregarAsync(docente, cancellationToken);

        return new DocenteRegistrado(id, expediente);
    }
}