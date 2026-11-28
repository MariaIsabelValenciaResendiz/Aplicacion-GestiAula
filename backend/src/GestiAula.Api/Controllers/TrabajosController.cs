using GestiAula.Application.Features.RegistrarTrabajo;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GestiAula.Api.Controllers;

/// <summary>Controller de actividades y exámenes: recibe la petición y la envía a Application.</summary>
[ApiController]
[Route("api/trabajos")]
public class TrabajosController : ControladorProfesorBase
{
    public TrabajosController(IMediator mediator, IHostEnvironment env) : base(mediator, env) { }

    // POST api/trabajos -> registra una actividad o examen con la calificación de cada alumno.
    [HttpPost]
    public Task<IActionResult> Registrar([FromBody] RegistrarTrabajoCommand command, CancellationToken ct) =>
        Ejecutar(async idProfesor =>
        {
            var resultado = await Mediator.Send(command with { IdProfesor = idProfesor }, ct);
            return StatusCode(StatusCodes.Status201Created, resultado);
        });
}
