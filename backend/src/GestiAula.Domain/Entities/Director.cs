namespace GestiAula.Domain.Entities;

public class Director
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string ApellidoPaterno { get; set; } = string.Empty;
    public string ApellidoMaterno { get; set; } = string.Empty;
    public string Curp { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string Telefono1 { get; set; } = string.Empty;
    public string? Telefono2 { get; set; }
    public string NombreUsuario { get; set; } = string.Empty;
    public string HashContrasena { get; set; } = string.Empty;
}