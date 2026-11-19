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
        var problema = excepcion switch
        {
            ValidationException validacion => Crear(
                StatusCodes.Status400BadRequest,
                "Datos inválidos",
                string.Join(" ", validacion.Errors.Select(e => e.ErrorMessage).Distinct())),
            ValidacionException => Crear(
                StatusCodes.Status400BadRequest, "Datos inválidos", excepcion.Message),
            CredencialesInvalidasException => Crear(
                StatusCodes.Status401Unauthorized, "No autorizado", excepcion.Message),
            ProhibidoException => Crear(
                StatusCodes.Status403Forbidden, "Acceso denegado", excepcion.Message),
            NoEncontradoException => Crear(
                StatusCodes.Status404NotFound, "No encontrado", excepcion.Message),
            ConflictoException => Crear(
                StatusCodes.Status409Conflict, "Conflicto", excepcion.Message),
            _ => ErrorInesperado(excepcion)
        };

        contexto.Response.StatusCode = problema.Status!.Value;
        await contexto.Response.WriteAsJsonAsync(problema);
    }

    private ProblemDetails ErrorInesperado(Exception excepcion)
    {
        _logger.LogError(excepcion, "Error no controlado en la API.");
        return Crear(
            StatusCodes.Status500InternalServerError,
            "Error del servidor",
            "Ocurrió un error inesperado. Inténtalo de nuevo.");
    }

    private static ProblemDetails Crear(int estado, string titulo, string detalle)
    {
        return new ProblemDetails
        {
            Status = estado,
            Title = titulo,
            Detail = detalle
        };
    }
}
