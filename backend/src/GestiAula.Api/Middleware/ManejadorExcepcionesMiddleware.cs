using FluentValidation;
using GestiAula.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace GestiAula.Api.Middleware;

public class ManejadorExcepcionesMiddleware
{
    private readonly RequestDelegate _siguiente;
    private readonly ILogger<ManejadorExcepcionesMiddleware> _logger;

    public ManejadorExcepcionesMiddleware(
        RequestDelegate siguiente,
        ILogger<ManejadorExcepcionesMiddleware> logger)
    {
        _siguiente = siguiente;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext contexto)
    {
        try
        {
            await _siguiente(contexto);
        }
        catch (Exception excepcion)
        {
            await EscribirRespuestaAsync(contexto, excepcion);
        }
    }

    private async Task EscribirRespuestaAsync(HttpContext contexto, Exception excepcion)
    {
        ProblemDetails problema;

        switch (excepcion)
        {
            case ValidationException validacion:
                problema = new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Datos inválidos",
                    Detail = string.Join(" ", validacion.Errors.Select(e => e.ErrorMessage).Distinct())
                };
                break;

            case CredencialesInvalidasException:
                problema = new ProblemDetails
                {
                    Status = StatusCodes.Status401Unauthorized,
                    Title = "No autorizado",
                    Detail = excepcion.Message
                };
                break;

            case NoEncontradoException:
                problema = new ProblemDetails
                {
                    Status = StatusCodes.Status404NotFound,
                    Title = "No encontrado",
                    Detail = excepcion.Message
                };
                break;

            default:
                _logger.LogError(excepcion, "Error no controlado en la API.");
                problema = new ProblemDetails
                {
                    Status = StatusCodes.Status500InternalServerError,
                    Title = "Error del servidor",
                    Detail = "Ocurrió un error inesperado. Inténtalo de nuevo."
                };
                break;
        }

        contexto.Response.StatusCode = problema.Status!.Value;
        await contexto.Response.WriteAsJsonAsync(problema);
    }
}