using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using GestiAula.Application.Common.Interfaces;
using GestiAula.Domain.Enums;
using Microsoft.IdentityModel.Tokens;

namespace GestiAula.Infrastructure.Services;

public class GeneradorTokenJwt : IGeneradorToken
{
    private readonly OpcionesJwt _opciones;

    public GeneradorTokenJwt(OpcionesJwt opciones)
    {
        _opciones = opciones;
    }

    public string Generar(int id, string nombre, RolUsuario rol)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, id.ToString()),
            new Claim(ClaimTypes.Name, nombre),
            new Claim(ClaimTypes.Role, rol.ToString())
        };

        var clave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_opciones.Clave));
        var credenciales = new SigningCredentials(clave, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _opciones.Emisor,
            audience: _opciones.Audiencia,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_opciones.MinutosDeVigencia),
            signingCredentials: credenciales);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}