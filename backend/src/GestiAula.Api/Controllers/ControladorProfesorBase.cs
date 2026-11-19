using GestiAula.Api.Auth;
using GestiAula.Domain.Exceptions;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GestiAula.Api.Controllers;

/// <summary>
/// Base común de los controllers del Profesor: identifica al profesor de la sesión y
/// traduce las excepciones de negocio a respuestas HTTP, para no repetir ese código.
/// (Los errores de FluentValidation los traduce el middleware global a 400.)
/// </summary>
public abstract class ControladorProfesorBase : ControllerBase
{
    protected readonly IMediator Mediator;
    private readonly IHostEnvironment _env;

    // .NET entrega IMediator y el ambiente (desarrollo/producción) solos.
    protected ControladorProfesorBase(IMediator mediator, IHostEnvironment env)
    {
        Mediator = mediator;
        _env = env;
    }

    /// <summary>Obtiene el id del profesor, ejecuta la acción y traduce las excepciones de negocio.</summary>
    protected async Task<IActionResult> Ejecutar(Func<int, Task<IActionResult>> accion)
    {
        var idProfesor = ProfesorActual.ObtenerId(HttpContext, _env);
        if (idProfesor is null)
            return Unauthorized(new ProblemDetails { Title = "No se pudo identificar al profesor.", Status = 401 });

        try
        {
            return await accion(idProfesor.Value);
        }
        catch (ValidacionException ex)   // datos inválidos del dominio -> 400
        {
            var errores = ex.Errores.ToDictionary(e => e.Key, e => e.Value);
            return ValidationProblem(new ValidationProblemDetails(errores));
        }
        catch (ConflictoException ex)    // dato repetido -> 409
        {
            return Conflict(new ProblemDetails { Title = ex.Message, Status = 409 });
        }
        catch (ProhibidoException ex)    // recurso ajeno -> 403
        {
            return StatusCode(StatusCodes.Status403Forbidden,
                new ProblemDetails { Title = ex.Message, Status = 403 });
        }
    }
}
