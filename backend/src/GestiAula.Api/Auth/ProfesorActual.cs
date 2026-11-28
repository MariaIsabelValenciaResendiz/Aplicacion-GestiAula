namespace GestiAula.Api.Auth;

/// <summary>
/// PROVISIONAL: mientras no exista el login, toma el id del profesor del encabezado
/// "X-Profesor-Id", y solo en el ambiente de desarrollo.
/// Cuando el login (con token) esté listo, este es el ÚNICO archivo que se cambia
/// para leer el id desde el token del usuario autenticado.
/// </summary>
public static class ProfesorActual
{
    public static int? ObtenerId(HttpContext http, IHostEnvironment env)
    {
        // Fuera de desarrollo nunca se confía en un encabezado: cualquiera podría escribirlo.
        if (!env.IsDevelopment())
            return null;

        return http.Request.Headers.TryGetValue("X-Profesor-Id", out var valor)
               && int.TryParse(valor, out var id)
            ? id
            : null;
    }
}