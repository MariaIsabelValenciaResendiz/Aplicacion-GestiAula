using GestiAula.Application.Features.ObtenerReporteCalificaciones;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GestiAula.Api.Controllers;

/// <summary>Controller del reporte de calificaciones: recibe la petición y la envía a Application.</summary>
[ApiController]
[Route("api/calificaciones")]
public class CalificacionesController : ControladorProfesorBase
{
    public CalificacionesController(IMediator mediator, IHostEnvironment env) : base(mediator, env) { }

    // GET api/calificaciones?idAsignatura=1&bimestre=2 -> reporte de la materia.
    // "bimestre" es opcional: sin él se calcula con todo el ciclo.
    [HttpGet]
    public Task<IActionResult> Reporte([FromQuery] int idAsignatura, [FromQuery] int? bimestre, CancellationToken ct) =>
        Ejecutar(async idProfesor =>
            Ok(await Mediator.Send(new ObtenerReporteCalificacionesQuery(idProfesor, idAsignatura, bimestre), ct)));
}
