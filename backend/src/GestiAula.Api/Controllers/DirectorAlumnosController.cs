using GestiAula.Application.Features.Alumnos.BuscarAlumnos;
using GestiAula.Application.Features.Alumnos.ObtenerDetalleAlumno;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestiAula.Api.Controllers;

[ApiController]
[Route("api/director/alumnos")]
[Authorize(Roles = "Director")]
public class DirectorAlumnosController : ControllerBase
{
    private readonly ISender _mediator;

    public DirectorAlumnosController(ISender mediator)
    {
        _mediator = mediator;
    }

    // Lista de resultados: GET api/director/alumnos?busqueda=maria
    [HttpGet]
    public async Task<IActionResult> Buscar([FromQuery] string? busqueda, CancellationToken cancellationToken)
    {
        var alumnos = await _mediator.Send(new BuscarAlumnosQuery(busqueda), cancellationToken);
        return Ok(alumnos);
    }

    // Datos, actividades, exámenes y asistencias de un alumno.
    [HttpGet("{alumnoId:int}")]
    public async Task<IActionResult> ObtenerDetalle(int alumnoId, CancellationToken cancellationToken)
    {
        var detalle = await _mediator.Send(new ObtenerDetalleAlumnoQuery(alumnoId), cancellationToken);
        return Ok(detalle);
    }
}
