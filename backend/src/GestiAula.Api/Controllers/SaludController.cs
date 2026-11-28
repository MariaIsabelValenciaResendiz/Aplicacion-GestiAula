using GestiAula.Application.Common.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GestiAula.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SaludController : ControllerBase
{
    private readonly IDbConnectionFactory _connectionFactory;

    public SaludController(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    [HttpGet]
    public IActionResult Get()
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();
        return Ok(new { estado = "conectado", baseDeDatos = connection.Database });
    }
}