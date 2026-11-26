using GestiAula.Application.Features.Docentes.ListarDocentes;
using GestiAula.Application.Features.Docentes.RegistrarDocente;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestiAula.Api.Controllers;

[ApiController]
[Route("api/director/docentes")]
[Authorize(Roles = "Director")]
public class DirectorDocentesController : ControllerBase
{
    private readonly ISender _mediator;

    public DirectorDocentesController(ISender mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> Listar(CancellationToken cancellationToken)
    {
        var docentes = await _mediator.Send(new ListarDocentesQuery(), cancellationToken);
        return Ok(docentes);
    }

    [HttpPost]
    public async Task<IActionResult> Registrar(
        [FromBody] RegistrarDocenteCommand comando,
        CancellationToken cancellationToken)
    {
        var docente = await _mediator.Send(comando, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, docente);
    }
}