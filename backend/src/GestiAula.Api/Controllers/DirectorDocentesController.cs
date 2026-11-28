using GestiAula.Application.Features.Docentes.BajaDocente;
using GestiAula.Application.Features.Docentes.BuscarDocente;
using GestiAula.Application.Features.Docentes.ListarDocentes;
using GestiAula.Application.Features.Docentes.ModificarDocente;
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

    // Para llenar el formulario de modificar y el de baja al escribir el expediente.
    [HttpGet("{expediente}")]
    public async Task<IActionResult> BuscarPorExpediente(
        string expediente,
        CancellationToken cancellationToken)
    {
        var docente = await _mediator.Send(new BuscarDocenteQuery(expediente), cancellationToken);
        return Ok(docente);
    }

    [HttpPost]
    public async Task<IActionResult> Registrar(
        [FromBody] RegistrarDocenteCommand comando,
        CancellationToken cancellationToken)
    {
        var docente = await _mediator.Send(comando, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, docente);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Modificar(
        int id,
        [FromBody] ModificarDocenteCommand comando,
        CancellationToken cancellationToken)
    {
        // El Id de la ruta es el que manda, aunque el cuerpo traiga otro.
        await _mediator.Send(comando with { Id = id }, cancellationToken);
        return NoContent();
    }

    [HttpPatch("{id:int}/baja")]
    public async Task<IActionResult> DarDeBaja(int id, CancellationToken cancellationToken)
    {
        await _mediator.Send(new BajaDocenteCommand(id), cancellationToken);
        return NoContent();
    }
}