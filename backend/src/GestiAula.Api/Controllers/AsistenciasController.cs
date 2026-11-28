using GestiAula.Application.Features.RegistrarAsistencia;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GestiAula.Api.Controllers;

/// <summary>Controller del pase de lista: recibe la petición y la envía a Application.</summary>
[ApiController]
[Route("api/asistencias")]
public class AsistenciasController : ControladorProfesorBase
{
    public AsistenciasController(IMediator mediator, IHostEnvironment env) : base(mediator, env) { }

    // POST api/asistencias -> guarda el pase de lista de un grupo en una fecha.
    [HttpPost]
    public Task<IActionResult> Registrar([FromBody] RegistrarAsistenciaCommand command, CancellationToken ct) =>
        Ejecutar(async idProfesor =>
        {
            var resultado = await Mediator.Send(command with { IdProfesor = idProfesor }, ct);
            return Ok(resultado);
        });
}
