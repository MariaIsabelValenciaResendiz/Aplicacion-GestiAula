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

    [HttpGet("alumno/{idAlumno:int}")]
    public async Task<ActionResult<AlumnoDelTutorDto>> ConsultarAlumno(int idAlumno)
    {
        var resultado = await _mediator.Send(new ConsultarAlumnoDelTutorQuery(idAlumno));
        return Ok(resultado);
    }
}
