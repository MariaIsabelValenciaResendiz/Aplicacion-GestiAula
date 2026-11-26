namespace GestiAula.Application.Common.Models;

/// <summary>Respuesta al registrar un docente: el Director necesita ver el expediente generado.</summary>
public record DocenteRegistrado(int Id, string Expediente);