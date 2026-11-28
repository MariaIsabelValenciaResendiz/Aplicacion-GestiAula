using MediatR;

namespace GestiAula.Application.Features.Docentes.ModificarDocente;

// El Id viene de la ruta (api/director/docentes/{id}). El expediente y la contraseña no se modifican aquí.
public record ModificarDocenteCommand(
    int Id,
    string Nombre,
    string ApellidoPaterno,
    string ApellidoMaterno,
    string Curp,
    DateTime FechaNacimiento,
    string Correo,
    string Telefono1,
    string? Telefono2) : IRequest<Unit>;