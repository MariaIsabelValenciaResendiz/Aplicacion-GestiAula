namespace GestiAula.Application.Common.Models;

/// <summary>Datos del docente para la lista del Director.</summary>
public record DocenteResumen(
    int Id,
    string Expediente,
    string Nombre,
    string ApellidoPaterno,
    string ApellidoMaterno,
    string Correo,
    bool Activo);