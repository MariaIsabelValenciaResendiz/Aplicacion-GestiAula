namespace GestiAula.Domain.Exceptions;

/// <summary>
/// Se lanza cuando lo que se quiere guardar choca con algo que ya existe
/// (por ejemplo, un alumno con el mismo CURP).
/// El Controller la traduce a HTTP 409.
/// </summary>
public class ConflictoException : Exception
{
    public ConflictoException(string mensaje) : base(mensaje)
    {
    }
}