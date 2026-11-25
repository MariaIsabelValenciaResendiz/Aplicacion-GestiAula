using GestiAula.Application.Common.Models;
using GestiAula.Application.Features.Grupos.ListarGrupos;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestiAula.Api.Controllers;

[ApiController]
[Route("api/director/grupos")]
[Authorize(Roles = "Director")]
public class DirectorGruposController : ControllerBase
{
    private readonly IMediator _mediator;

    public DirectorGruposController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<GrupoResumen>>> Listar()
    {
        var grupos = await _mediator.Send(new ListarGruposQuery());
        return Ok(grupos);
    }
}