using GestiAula.Application.Features.ConsultarAlumnoDelTutor;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GestiAula.Api.Controllers;

[ApiController]
[Route("api/tutor")]
public class TutorController : ControllerBase
{
    private readonly IMediator _mediator;

    public TutorController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("alumno")]
    public async Task<ActionResult<AlumnoDelTutorDto>> ConsultarAlumno()
    {
        var resultado = await _mediator.Send(new ConsultarAlumnoDelTutorQuery());
        return Ok(resultado);
    }
}
