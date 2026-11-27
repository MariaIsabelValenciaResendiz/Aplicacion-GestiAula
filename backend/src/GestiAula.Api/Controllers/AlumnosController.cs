using GestiAula.Api.Auth;
using GestiAula.Application.Features.ListarAlumnosPorGrupo;
using GestiAula.Application.Features.ListarGruposDelProfesor;
using GestiAula.Application.Features.RegistrarAlumno;
using GestiAula.Application.Features.RestablecerContrasenaTutor;
using GestiAula.Domain.Exceptions;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GestiAula.Api.Controllers;

/// <summary>
/// Controller: solo recibe la petición HTTP y la envía a Application con IMediator.
/// No tiene lógica de negocio: eso vive en los Handlers.
/// </summary>
[ApiController]
[Route("api")]
public class AlumnosController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IHostEnvironment _env;

    // .NET entrega IMediator y el ambiente (desarrollo/producción) solos.
    public AlumnosController(IMediator mediator, IHostEnvironment env)
    {
        _mediator = mediator;
        _env = env;
    }

    // GET api/profesor/grupos -> grupos del profesor (para el selector de la pantalla).
    [HttpGet("profesor/grupos")]
    public Task<IActionResult> MisGrupos(CancellationToken ct) =>
        Ejecutar(async idProfesor =>
            Ok(await _mediator.Send(new ListarGruposDelProfesorQuery(idProfesor), ct)));

    // GET api/alumnos?grupoId=1 -> alumnos del grupo, con su número de lista.
    [HttpGet("alumnos")]
    public Task<IActionResult> ListarPorGrupo([FromQuery] int grupoId, CancellationToken ct) =>
        Ejecutar(async idProfesor =>
            Ok(await _mediator.Send(new ListarAlumnosPorGrupoQuery(idProfesor, grupoId), ct)));

    // POST api/alumnos -> registra alumno + tutor y devuelve expediente y contraseña temporal.
    [HttpPost("alumnos")]
    public Task<IActionResult> Registrar([FromBody] RegistrarAlumnoCommand command, CancellationToken ct) =>
        Ejecutar(async idProfesor =>
        {
            // El profesor sale de la sesión, nunca del cuerpo de la petición:
            // si el cliente manda otro, "with" lo reemplaza.
            var resultado = await _mediator.Send(command with { IdProfesor = idProfesor }, ct);
            return StatusCode(StatusCodes.Status201Created, resultado);
        });

    // POST api/alumnos/{alumnoId}/restablecer-contrasena -> contraseña nueva para el Tutor.
    // Solo funciona con alumnos de los grupos del profesor. La contraseña se devuelve una sola vez.
    [HttpPost("alumnos/{alumnoId:int}/restablecer-contrasena")]
    public Task<IActionResult> RestablecerContrasena(int alumnoId, CancellationToken ct) =>
        Ejecutar(async idProfesor =>
            Ok(await _mediator.Send(new RestablecerContrasenaTutorCommand(idProfesor, alumnoId), ct)));

    // Identifica al profesor y traduce las excepciones de negocio a respuestas HTTP.
    private async Task<IActionResult> Ejecutar(Func<int, Task<IActionResult>> accion)
    {
        var idProfesor = ProfesorActual.ObtenerId(HttpContext, _env);
        if (idProfesor is null)
            return Unauthorized(new ProblemDetails { Title = "No se pudo identificar al profesor.", Status = 401 });

        try
        {
            return await accion(idProfesor.Value);
        }
        catch (ValidacionException ex)   // datos inválidos -> 400
        {
            var errores = ex.Errores.ToDictionary(e => e.Key, e => e.Value);
            return ValidationProblem(new ValidationProblemDetails(errores));
        }
        catch (ConflictoException ex)    // dato repetido (CURP) -> 409
        {
            return Conflict(new ProblemDetails { Title = ex.Message, Status = 409 });
        }
        catch (ProhibidoException ex)    // grupo ajeno -> 403
        {
            return StatusCode(StatusCodes.Status403Forbidden,
                new ProblemDetails { Title = ex.Message, Status = 403 });
        }
    }
}
