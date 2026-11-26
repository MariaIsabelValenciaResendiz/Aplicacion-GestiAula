using GestiAula.Application.Common.Models;
using MediatR;

namespace GestiAula.Application.Features.Docentes.ListarDocentes;

public record ListarDocentesQuery : IRequest<IReadOnlyList<DocenteResumen>>;