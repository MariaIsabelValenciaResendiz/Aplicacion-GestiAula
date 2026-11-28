namespace GestiAula.Application.Common.Models;

/// <summary>Datos completos de un docente, para llenar el formulario de modificar y de baja.</summary>
public record DocenteDetalle(
    int Id,
    string Expediente,
    string Nombre,
    string ApellidoPaterno,
    string ApellidoMaterno,
    string Curp,
    DateTime? FechaNacimiento,
    string Correo,
    string Telefono1,
    string? Telefono2,
    bool Activo);