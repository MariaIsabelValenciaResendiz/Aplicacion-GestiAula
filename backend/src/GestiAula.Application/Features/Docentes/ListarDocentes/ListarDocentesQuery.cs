using GestiAula.Application.Common.Models;
using MediatR;

namespace GestiAula.Application.Features.Docentes.ListarDocentes;

// SoloActivos = true es para el popup de asignar docente a un grupo.
public record ListarDocentesQuery(bool SoloActivos = false) : IRequest<IReadOnlyList<DocenteResumen>>;