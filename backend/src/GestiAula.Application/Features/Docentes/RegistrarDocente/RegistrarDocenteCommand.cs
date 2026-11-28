using GestiAula.Application.Common.Models;
using MediatR;

namespace GestiAula.Application.Features.Docentes.RegistrarDocente;

public record RegistrarDocenteCommand(
    string Nombre,
    string ApellidoPaterno,
    string ApellidoMaterno,
    string Curp,
    DateTime FechaNacimiento,
    string Correo,
    string Telefono1,
    string? Telefono2,
    string Contrasena) : IRequest<DocenteRegistrado>;