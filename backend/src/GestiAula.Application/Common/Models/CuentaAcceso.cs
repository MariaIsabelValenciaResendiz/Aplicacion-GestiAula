using GestiAula.Domain.Enums;

namespace GestiAula.Application.Common.Models;

public class CuentaAcceso
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string HashContrasena { get; set; } = string.Empty;
    public RolUsuario Rol { get; set; }
}