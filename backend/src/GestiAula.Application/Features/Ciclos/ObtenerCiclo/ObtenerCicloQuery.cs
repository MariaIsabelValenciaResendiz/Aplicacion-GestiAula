using GestiAula.Application.Common.Models;
using MediatR;

namespace GestiAula.Application.Features.Ciclos.ObtenerCiclo;

public record ObtenerCicloQuery(int Id) : IRequest<CicloDetalle>;