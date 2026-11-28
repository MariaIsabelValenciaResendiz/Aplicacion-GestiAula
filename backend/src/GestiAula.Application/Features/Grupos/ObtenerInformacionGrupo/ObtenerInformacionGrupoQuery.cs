using MediatR;

namespace GestiAula.Application.Features.Grupos.ObtenerInformacionGrupo;

public record ObtenerInformacionGrupoQuery(int GrupoId) : IRequest<InformacionGrupoDto>;
