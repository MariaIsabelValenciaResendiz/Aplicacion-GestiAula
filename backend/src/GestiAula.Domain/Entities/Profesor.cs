namespace GestiAula.Domain.Entities;

public class Profesor
{
    public int Id { get; set; }

    // Identificador del docente: año de ingreso + consecutivo (por ejemplo 20260001). Único.
    public string Expediente { get; set; } = string.Empty;

    public string Nombre { get; set; } = string.Empty;
    public string ApellidoPaterno { get; set; } = string.Empty;
    public string ApellidoMaterno { get; set; } = string.Empty;
    public string Curp { get; set; } = string.Empty;

    // Es DateTime, pero solo importa la fecha. Vacía en los docentes que ya existían.
    public DateTime? FechaNacimiento { get; set; }

    public string Correo { get; set; } = string.Empty;
    public string Telefono1 { get; set; } = string.Empty;
    public string? Telefono2 { get; set; }
    public string NombreUsuario { get; set; } = string.Empty;
    public string HashContrasena { get; set; } = string.Empty;

    // false = docente dado de baja (ya no aparece al asignar grupos ni puede iniciar sesión).
    public bool Activo { get; set; } = true;

    public int DirectorId { get; set; }
    public Director Director { get; set; } = null!;
}