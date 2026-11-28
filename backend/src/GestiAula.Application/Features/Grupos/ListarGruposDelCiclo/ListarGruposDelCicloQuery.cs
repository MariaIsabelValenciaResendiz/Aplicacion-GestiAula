using GestiAula.Application.Common.Models;
using MediatR;

namespace GestiAula.Application.Features.Grupos.ListarGruposDelCiclo;

public record ListarGruposDelCicloQuery(int CicloId) : IRequest<IReadOnlyList<GrupoCicloResumen>>;