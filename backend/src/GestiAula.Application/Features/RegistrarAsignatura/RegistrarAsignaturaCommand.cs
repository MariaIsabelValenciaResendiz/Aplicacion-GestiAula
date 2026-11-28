using GestiAula.Application.Features.ListarAsignaturasPorGrupo;
using MediatR;

namespace GestiAula.Application.Features.RegistrarAsignatura;

/// <summary>
/// Command (CQRS): orden de registrar una asignatura nueva en un grupo.
/// IdProfesor va primero y lo llena el Controller con el profesor de la sesión.
/// </summary>
public record RegistrarAsignaturaCommand(
    int IdProfesor,
    int IdGrupo,
    string Nombre,
    int PctActividades,
    int PctExamenes,
    int PctAsistencia) : IRequest<AsignaturaDto>;
