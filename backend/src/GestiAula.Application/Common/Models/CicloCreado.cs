namespace GestiAula.Application.Common.Models;

/// <summary>Respuesta al crear un ciclo: su Id y cuántos grupos se copiaron del ciclo anterior.</summary>
public record CicloCreado(int Id, int GruposCopiados);