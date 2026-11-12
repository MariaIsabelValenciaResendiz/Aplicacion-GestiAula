using GestiAula.Application.Features.Auth.Login;
using GestiAula.Domain.Exceptions;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GestiAula.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginCommand command)
    {
        if (string.IsNullOrWhiteSpace(command.Usuario) || string.IsNullOrWhiteSpace(command.Contrasena))
        {
            return BadRequest(new { mensaje = "Escribe tu usuario y tu contraseña." });
        }

        try
        {
            var resultado = await _mediator.Send(command);
            return Ok(resultado);
        }
        catch (CredencialesInvalidasException ex)
        {
            return Unauthorized(new { mensaje = ex.Message });
        }
    }
}