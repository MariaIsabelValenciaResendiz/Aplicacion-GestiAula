using System.Security.Claims;

namespace GestiAula.Api.Auth;

/// <summary>
/// Obtiene el id del profesor desde el token JWT del usuario autenticado.
/// Los claims NameIdentifier y Role los escribe GeneradorTokenJwt al iniciar sesión.
/// Devuelve null si no hay sesión o si el usuario no es Profesor.
/// </summary>
public static class ProfesorActual
{
    public static int? ObtenerId(HttpContext http, IHostEnvironment env)
    {
        var usuario = http.User;

        if (usuario.Identity?.IsAuthenticated != true)
            return null;

        if (!usuario.IsInRole("Profesor"))
            return null;

        return int.TryParse(usuario.FindFirstValue(ClaimTypes.NameIdentifier), out var id)
            ? id
            : null;
    }
}
