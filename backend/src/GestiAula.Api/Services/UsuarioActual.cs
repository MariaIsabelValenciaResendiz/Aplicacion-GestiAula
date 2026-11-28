using System.Security.Claims;
using GestiAula.Application.Common.Interfaces;
using GestiAula.Domain.Enums;
using GestiAula.Domain.Exceptions;

namespace GestiAula.Api.Services;

/// <summary>
/// Lee del token JWT (ya validado por el middleware de autenticación) quién hace la petición.
/// Los claims NameIdentifier y Role los escribe GeneradorTokenJwt al iniciar sesión.
/// Para un Tutor, el Id es el IdAlumno.
/// </summary>
public class UsuarioActual : IUsuarioActual
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UsuarioActual(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private ClaimsPrincipal? Usuario => _httpContextAccessor.HttpContext?.User;

    public int Id =>
        int.TryParse(Usuario?.FindFirstValue(ClaimTypes.NameIdentifier), out var id)
            ? id
            : throw new ProhibidoException("No se pudo identificar al usuario de la sesión.");

    public RolUsuario Rol =>
        Enum.TryParse<RolUsuario>(Usuario?.FindFirstValue(ClaimTypes.Role), out var rol)
            ? rol
            : throw new ProhibidoException("No se pudo identificar el rol del usuario.");
}
