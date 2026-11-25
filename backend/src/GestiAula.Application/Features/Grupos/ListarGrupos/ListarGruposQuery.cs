using GestiAula.Application.Common.Models;
using MediatR;

namespace GestiAula.Application.Features.Grupos.ListarGrupos;

public record ListarGruposQuery : IRequest<IReadOnlyList<GrupoResumen>>;