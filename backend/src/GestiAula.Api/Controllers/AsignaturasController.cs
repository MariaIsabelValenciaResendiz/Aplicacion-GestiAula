using GestiAula.Application.Features.ListarAsignaturasPorGrupo;
using GestiAula.Application.Features.RegistrarAsignatura;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GestiAula.Api.Controllers;

/// <summary>
/// Controller: solo recibe la petición HTTP y la envía a Application con IMediator.
/// No tiene lógica de negocio: eso vive en los Handlers.
/// </summary>
[ApiController]
[Route("api/asignaturas")]
public class AsignaturasController : ControladorProfesorBase
{
    public AsignaturasController(IMediator mediator, IHostEnvironment env) : base(mediator, env) { }

    // GET api/asignaturas?grupoId=1 -> asignaturas del grupo.
    [HttpGet]
    public Task<IActionResult> ListarPorGrupo([FromQuery] int grupoId, CancellationToken ct) =>
        Ejecutar(async idProfesor =>
            Ok(await Mediator.Send(new ListarAsignaturasPorGrupoQuery(idProfesor, grupoId), ct)));

    // POST api/asignaturas -> registra una asignatura y devuelve la creada.
    [HttpPost]
    public Task<IActionResult> Registrar([FromBody] RegistrarAsignaturaCommand command, CancellationToken ct) =>
        Ejecutar(async idProfesor =>
        {
            // El profesor sale de la sesión, nunca del cuerpo: "with" reemplaza el que mande el cliente.
            var creada = await Mediator.Send(command with { IdProfesor = idProfesor }, ct);
            return StatusCode(StatusCodes.Status201Created, creada);
        });
}
