using MediatR;

namespace GestiAula.Application.Features.Docentes.BajaDocente;

public record BajaDocenteCommand(int Id) : IRequest<Unit>;