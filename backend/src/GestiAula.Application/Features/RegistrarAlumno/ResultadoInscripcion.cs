namespace GestiAula.Application.Features.RegistrarAlumno;

/// <summary>
/// Lo que el repositorio devuelve cuando la inscripción se guardó.
/// El expediente lo generó el sistema dentro de la transacción.
/// </summary>
public record ResultadoInscripcion(int IdAlumno, string Expediente);