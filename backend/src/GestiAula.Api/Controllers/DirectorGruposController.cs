using GestiAula.Application.Features.Grupos.AsignarDocente;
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