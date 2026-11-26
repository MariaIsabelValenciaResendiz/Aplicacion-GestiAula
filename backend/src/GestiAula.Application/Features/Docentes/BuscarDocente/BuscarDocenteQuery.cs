using GestiAula.Application.Common.Models;
using MediatR;

namespace GestiAula.Application.Features.Docentes.BuscarDocente;

public record BuscarDocenteQuery(string Expediente) : IRequest<DocenteDetalle>;