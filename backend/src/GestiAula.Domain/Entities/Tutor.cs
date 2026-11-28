namespace GestiAula.Domain.Entities;

/// <summary>
/// Representa una fila de la tabla `tutor`: la persona responsable del alumno
/// (mamá, papá u otro responsable). Un mismo tutor puede tener varios alumnos.
/// </summary>
public class Tutor
{
    // Llave primaria (columna idTutor). La genera MySQL con AUTO_INCREMENT.
    public int IdTutor { get; set; }

    public string Nombre { get; set; } = string.Empty;

    // Apellido paterno (columna apellidoT1) y materno (columna apellidoT2).
    public string Apellido1 { get; set; } = string.Empty;
    public string Apellido2 { get; set; } = string.Empty;

    // Columna curp (máximo 20 caracteres).
    public string Curp { get; set; } = string.Empty;

    // Columna tel1: teléfono principal.
    public string Telefono1 { get; set; } = string.Empty;

    // Columna tel2: teléfono opcional. El signo ? significa que puede ser nulo.
    public string? Telefono2 { get; set; }

    // Columna direccion. Hoy admite 120 caracteres;
    // el script 02 de la líder la sube a 200.
    public string Direccion { get; set; } = string.Empty;
}