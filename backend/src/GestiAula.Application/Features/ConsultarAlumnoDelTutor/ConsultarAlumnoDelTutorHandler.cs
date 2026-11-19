using GestiAula.Application.Common.Interfaces;
using GestiAula.Domain.Enums;
using GestiAula.Domain.Exceptions;
using MediatR;

namespace GestiAula.Application.Features.ConsultarAlumnoDelTutor;

/// <summary>
/// Handler: comprueba que quien consulta sea un tutor, toma el id del alumno del
/// usuario autenticado y pide los datos al repositorio. Si el alumno no existe,
/// lanza NoEncontradoException y el middleware responde 404.
/// </summary>
public class ConsultarAlumnoDelTutorHandler
    : IRequestHandler<ConsultarAlumnoDelTutorQuery, AlumnoDelTutorDto>
{
    private readonly ITutorRepository _tutores;
    private readonly IUsuarioActual _usuarioActual;

    public ConsultarAlumnoDelTutorHandler(ITutorRepository tutores, IUsuarioActual usuarioActual)
    {
        _tutores = tutores;
        _usuarioActual = usuarioActual;
    }

    public async Task<AlumnoDelTutorDto> Handle(
        ConsultarAlumnoDelTutorQuery request, CancellationToken cancellationToken)
    {
        // Solo un tutor puede ver esta información.
        if (_usuarioActual.Rol != RolUsuario.Tutor)
            throw new ProhibidoException("Solo el tutor puede consultar esta información.");

        // El tutor solo ve a SU hijo: el id sale del usuario autenticado, nunca de la petición.
        var alumno = await _tutores.ObtenerAlumnoAsync(_usuarioActual.Id, cancellationToken);

        if (alumno is null)
            throw new NoEncontradoException("No se encontró el alumno.");

        return alumno;
    }
}
