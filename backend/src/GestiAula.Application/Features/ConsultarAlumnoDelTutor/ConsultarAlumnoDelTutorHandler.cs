using GestiAula.Application.Common.Interfaces;
using GestiAula.Domain.Exceptions;
using MediatR;

namespace GestiAula.Application.Features.ConsultarAlumnoDelTutor;

/// <summary>
/// Handler: pide los datos al repositorio. Si el alumno no existe, lanza
/// NoEncontradoException y el middleware responde 404.
/// </summary>
public class ConsultarAlumnoDelTutorHandler
    : IRequestHandler<ConsultarAlumnoDelTutorQuery, AlumnoDelTutorDto>
{
    private readonly ITutorRepository _tutores;

    public ConsultarAlumnoDelTutorHandler(ITutorRepository tutores)
    {
        _tutores = tutores;
    }

    public async Task<AlumnoDelTutorDto> Handle(
        ConsultarAlumnoDelTutorQuery request, CancellationToken cancellationToken)
    {
        var alumno = await _tutores.ObtenerAlumnoAsync(request.IdAlumno, cancellationToken);

        if (alumno is null)
            throw new NoEncontradoException("No se encontró el alumno.");

        return alumno;
    }
}
