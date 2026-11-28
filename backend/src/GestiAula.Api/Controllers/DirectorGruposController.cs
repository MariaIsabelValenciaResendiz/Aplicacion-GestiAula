using GestiAula.Application.Features.Grupos.AsignarDocente;
using GestiAula.Application.Features.Grupos.ObtenerInformacionGrupo;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestiAula.Api.Controllers;

// Cuerpo de la petición: el Id del grupo viene en la ruta.
public record AsignarDocenteSolicitud(int ProfesorId);

[ApiController]
[Route("api/director/grupos")]
[Authorize(Roles = "Director")]
public class DirectorGruposController : ControllerBase
{
    private readonly ISender _mediator;

    public DirectorGruposController(ISender mediator)
    {
        _mediator = mediator;
    }

    // Tabla de "Información de grupos": alumnos, materias y calificación final por bimestre.
    [HttpGet("{grupoId:int}/informacion")]
    public async Task<IActionResult> ObtenerInformacion(int grupoId, CancellationToken cancellationToken)
    {
        var informacion = await _mediator.Send(new ObtenerInformacionGrupoQuery(grupoId), cancellationToken);
        return Ok(informacion);
    }

    [HttpPut("{grupoId:int}/docente")]
    public async Task<IActionResult> AsignarDocente(
        int grupoId,
        [FromBody] AsignarDocenteSolicitud solicitud,
        CancellationToken cancellationToken)
    {
        await _mediator.Send(new AsignarDocenteCommand(grupoId, solicitud.ProfesorId), cancellationToken);
        return NoContent();
    }
}
