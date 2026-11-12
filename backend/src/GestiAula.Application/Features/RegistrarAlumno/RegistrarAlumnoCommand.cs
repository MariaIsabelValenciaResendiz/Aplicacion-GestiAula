using MediatR;

namespace GestiAula.Application.Features.RegistrarAlumno;

/// <summary>
/// Command (orden que modifica datos): registrar un alumno junto con su tutor.
/// Implementar IRequest le dice a MediatR que este Command devuelve un RegistrarAlumnoResult.
/// </summary>
/// <remarks>
/// IdProfesor NO lo manda el usuario: el Controller lo asigna desde la sesión.
/// Si el cliente lo incluye en el JSON, se sobrescribe.
/// </remarks>
public record RegistrarAlumnoCommand(
    int IdProfesor,
    int IdGrupo,
    string Nombre,
    string Apellido1,
    string Apellido2,
    string Curp,
    DateTime FechaNacimiento,
    string Direccion,
    DatosTutor Tutor) : IRequest<RegistrarAlumnoResult>;