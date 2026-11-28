namespace GestiAula.Domain.Exceptions;

/// <summary>
/// Se lanza cuando los datos que llegan no cumplen las reglas (campo vacío, CURP mal escrito...).
/// El Controller la traduce a HTTP 400.
/// </summary>
public class ValidacionException : Exception
{
    // Errores por campo: la llave es el nombre del campo (por ejemplo "tutor.curp")
    // y el valor es la lista de mensajes de ese campo.
    public IReadOnlyDictionary<string, string[]> Errores { get; }

    public ValidacionException(IReadOnlyDictionary<string, string[]> errores)
        : base("Hay datos inválidos.")
    {
        Errores = errores;
    }
}