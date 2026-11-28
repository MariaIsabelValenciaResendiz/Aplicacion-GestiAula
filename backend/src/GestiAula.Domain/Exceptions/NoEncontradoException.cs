namespace GestiAula.Domain.Exceptions;
/// <summary>
/// Se lanza cuando un dato que se pidió no existe (por ejemplo, un alumno).
/// El middleware la convierte en una respuesta 404.
/// </summary>
public class NoEncontradoException : Exception
{
    public NoEncontradoException(string mensaje) : base(mensaje)
    {
    }
}
