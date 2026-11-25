using GestiAula.Application.Common.Models;
using GestiAula.Application.Features.Ciclos.ListarCiclos;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestiAula.Api.Controllers;

[ApiController]
[Route("api/director/ciclos")]
[Authorize(Roles = "Director")]
public class DirectorCiclosController : ControllerBase
{
    private readonly IMediator _mediator;

    public DirectorCiclosController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CicloEscolarResumen>>> Listar()
    {
        var ciclos = await _mediator.Send(new ListarCiclosQuery());
        return Ok(ciclos);
    }
}