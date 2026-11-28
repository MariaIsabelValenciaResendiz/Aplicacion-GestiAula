using System.Text.RegularExpressions;
using GestiAula.Domain.Exceptions;

namespace GestiAula.Application.Features.RegistrarAlumno;

/// <summary>
/// Revisa que los datos del Command cumplan las reglas antes de guardar.
/// Es una clase estática: no necesita registrarse ni instalar paquetes.
/// Los límites de longitud coinciden con las columnas de la base de datos.
/// </summary>
public static class RegistrarAlumnoValidator
{
    // CURP: exactamente 18 letras mayúsculas o números.
    private static readonly Regex CurpRegex = new("^[A-Z0-9]{18}$", RegexOptions.Compiled);

    // Teléfono: exactamente 10 dígitos.
    private static readonly Regex TelefonoRegex = new(@"^\d{10}$", RegexOptions.Compiled);

    /// <summary>Lanza ValidacionException con los errores por campo si algo no cumple.</summary>
    public static void Validar(RegistrarAlumnoCommand c)
    {
        // La llave es el nombre del campo (igual al del formulario de Angular).
        var errores = new Dictionary<string, List<string>>();

        void Agregar(string campo, string mensaje)
        {
            if (!errores.TryGetValue(campo, out var lista))
            {
                lista = new List<string>();
                errores[campo] = lista;
            }
            lista.Add(mensaje);
        }

        void Texto(string campo, string? valor, int max, string etiqueta)
        {
            if (string.IsNullOrWhiteSpace(valor))
                Agregar(campo, $"{etiqueta} es obligatorio.");
            else if (valor.Trim().Length > max)
                Agregar(campo, $"{etiqueta} admite máximo {max} caracteres.");
        }

        void Curp(string campo, string? valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
                Agregar(campo, "El CURP es obligatorio.");
            else if (!CurpRegex.IsMatch(valor.Trim().ToUpperInvariant()))
                Agregar(campo, "El CURP debe tener 18 caracteres (letras y números).");
        }

        // Datos del alumno
        if (c.IdGrupo <= 0) Agregar("idGrupo", "Selecciona un grupo.");
        Texto("nombre", c.Nombre, 40, "El nombre");
        Texto("apellido1", c.Apellido1, 25, "El apellido paterno");
        Texto("apellido2", c.Apellido2, 25, "El apellido materno");
        Curp("curp", c.Curp);
        Texto("direccion", c.Direccion, 120, "La dirección");

        if (c.FechaNacimiento == default)
            Agregar("fechaNacimiento", "La fecha de nacimiento es obligatoria.");
        else if (c.FechaNacimiento.Date > DateTime.Today)
            Agregar("fechaNacimiento", "La fecha de nacimiento no puede ser futura.");

        // Datos del tutor
        var t = c.Tutor;
        if (t is null)
        {
            Agregar("tutor", "Los datos del tutor son obligatorios.");
        }
        else
        {
            Texto("tutor.nombre", t.Nombre, 40, "El nombre del tutor");
            Texto("tutor.apellido1", t.Apellido1, 25, "El apellido paterno del tutor");
            Texto("tutor.apellido2", t.Apellido2, 25, "El apellido materno del tutor");
            Curp("tutor.curp", t.Curp);
            Texto("tutor.direccion", t.Direccion, 200, "La dirección del tutor");

            if (string.IsNullOrWhiteSpace(t.Telefono1) || !TelefonoRegex.IsMatch(t.Telefono1.Trim()))
                Agregar("tutor.telefono1", "El teléfono debe tener 10 dígitos.");

            // El teléfono 2 es opcional, pero si se escribe debe ser válido.
            if (!string.IsNullOrWhiteSpace(t.Telefono2) && !TelefonoRegex.IsMatch(t.Telefono2.Trim()))
                Agregar("tutor.telefono2", "El teléfono alterno debe tener 10 dígitos.");
        }

        if (errores.Count > 0)
        {
            throw new ValidacionException(
                errores.ToDictionary(e => e.Key, e => e.Value.ToArray()));
        }
    }
}