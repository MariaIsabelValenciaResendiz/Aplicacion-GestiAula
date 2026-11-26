using GestiAula.Application.Features.Ciclos.CrearCiclo;
using GestiAula.Application.Features.Ciclos.FinalizarCiclo;
using GestiAula.Application.Features.Ciclos.IniciarCiclo;
using GestiAula.Application.Features.Ciclos.ListarCiclos;
using GestiAula.Application.Features.Ciclos.ModificarCiclo;
using GestiAula.Application.Features.Ciclos.ObtenerCiclo;
using GestiAula.Application.Features.Grupos.ListarGruposDelCiclo;
using GestiAula.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestiAula.Api.Controllers;

[ApiController]
[Route("api/director/ciclos")]
[Authorize(Roles = "Director")]
public class DirectorCiclosController : ControllerBase
{
    private readonly ISender _mediator;

    public DirectorCiclosController(ISender mediator)
    {
        _mediator = mediator;
    }

    // Ejemplo: api/director/ciclos?busqueda=2026&estado=EnCurso (los dos filtros son opcionales).
    [HttpGet]
    public async Task<IActionResult> Listar(
        [FromQuery] string? busqueda,
        [FromQuery] EstadoCiclo? estado,
        CancellationToken cancellationToken)
    {
        var ciclos = await _mediator.Send(new ListarCiclosQuery(busqueda, estado), cancellationToken);
        return Ok(ciclos);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obtener(int id, CancellationToken cancellationToken)
    {
        var ciclo = await _mediator.Send(new ObtenerCicloQuery(id), cancellationToken);
        return Ok(ciclo);
    }

    // Los grupos del ciclo, con su docente y su total de alumnos (para la ventana de asignar docente).
    [HttpGet("{id:int}/grupos")]
    public async Task<IActionResult> ListarGrupos(int id, CancellationToken cancellationToken)
    {
        var grupos = await _mediator.Send(new ListarGruposDelCicloQuery(id), cancellationToken);
        return Ok(grupos);
    }

    [HttpPost]
    public async Task<IActionResult> Crear(
        [FromBody] CrearCicloCommand comando,
        CancellationToken cancellationToken)
    {
        var ciclo = await _mediator.Send(comando, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, ciclo);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Modificar(
        int id,
        [FromBody] ModificarCicloCommand comando,
        CancellationToken cancellationToken)
    {
        // El Id de la ruta es el que manda, aunque el cuerpo traiga otro.
        await _mediator.Send(comando with { Id = id }, cancellationToken);
        return NoContent();
    }

    [HttpPatch("{id:int}/iniciar")]
    public async Task<IActionResult> Iniciar(int id, CancellationToken cancellationToken)
    {
        await _mediator.Send(new IniciarCicloCommand(id), cancellationToken);
        return NoContent();
    }

    [HttpPatch("{id:int}/finalizar")]
    public async Task<IActionResult> Finalizar(int id, CancellationToken cancellationToken)
    {
        await _mediator.Send(new FinalizarCicloCommand(id), cancellationToken);
        return NoContent();
    }
}