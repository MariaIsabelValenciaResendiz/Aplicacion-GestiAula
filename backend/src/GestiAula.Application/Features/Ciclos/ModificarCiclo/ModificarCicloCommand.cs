using MediatR;

namespace GestiAula.Application.Features.Ciclos.ModificarCiclo;

// El Id viene de la ruta. El nombre y el estado no se cambian aquí.
public record ModificarCicloCommand(
    int Id,
    DateTime FechaInicio,
    DateTime FechaFin,
    string? Descripcion) : IRequest<Unit>;