using MediatR;

namespace GestiAula.Application.Features.Grupos.AsignarDocente;

public record AsignarDocenteCommand(int GrupoId, int ProfesorId) : IRequest<Unit>;