namespace GestiAula.Domain.Exceptions;

/// <summary>
/// Se lanza cuando el usuario no tiene permiso para esa acción
/// (por ejemplo, registrar un alumno en un grupo que no es suyo).
/// El Controller la traduce a HTTP 403.
/// </summary>
public class ProhibidoException : Exception
{
    public ProhibidoException(string mensaje) : base(mensaje)
    {
    }
}