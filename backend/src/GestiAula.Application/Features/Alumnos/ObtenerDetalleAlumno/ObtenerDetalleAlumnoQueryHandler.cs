using GestiAula.Application.Common.Interfaces;
using GestiAula.Domain.Enums;
using GestiAula.Domain.Exceptions;
using MediatR;

namespace GestiAula.Application.Features.Alumnos.ObtenerDetalleAlumno;

public class ObtenerDetalleAlumnoQueryHandler
    : IRequestHandler<ObtenerDetalleAlumnoQuery, AlumnoDetalleDto>
{
    private static readonly string[] NombresMes =
    {
        "enero", "febrero", "marzo", "abril", "mayo", "junio",
        "julio", "agosto", "septiembre", "octubre", "noviembre", "diciembre"
    };

    private readonly IBusquedaAlumnoRepository _alumnos;
    private readonly IInformacionGrupoRepository _grupos;

    public ObtenerDetalleAlumnoQueryHandler(
        IBusquedaAlumnoRepository alumnos,
        IInformacionGrupoRepository grupos)
    {
        _alumnos = alumnos;
        _grupos = grupos;
    }

    public async Task<AlumnoDetalleDto> Handle(
        ObtenerDetalleAlumnoQuery request,
        CancellationToken cancellationToken)
    {
        var alumno = await _alumnos.ObtenerDetalleAsync(request.AlumnoId, cancellationToken)
            ?? throw new NoEncontradoException("No se encontró el alumno.");

        // El número de lista es la posición del alumno en su grupo (mismo orden que "Información de grupos").
        var companeros = await _grupos.ListarAlumnosAsync(alumno.IdGrupo, cancellationToken);
        var numeroLista = 0;
        for (var i = 0; i < companeros.Count; i++)
        {
            if (companeros[i].IdAlumno == alumno.IdAlumno)
            {
                numeroLista = i + 1;
                break;
            }
        }

        var trabajos = await _alumnos.ListarTrabajosAsync(alumno.IdAlumno, cancellationToken);
        var asistencias = await _alumnos.ListarAsistenciasAsync(alumno.IdAlumno, cancellationToken);

        var actividades = ConvertirTrabajos(trabajos, TipoTrabajo.Actividad);
        var examenes = ConvertirTrabajos(trabajos, TipoTrabajo.Examen);

        var porMes = asistencias
            .GroupBy(a => new { a.Fecha.Year, a.Fecha.Month })
            .OrderBy(g => g.Key.Year)
            .ThenBy(g => g.Key.Month)
            .Select(g => new AsistenciaMesDto(
                g.Key.Year,
                g.Key.Month,
                $"{NombresMes[g.Key.Month - 1]} {g.Key.Year}",
                g.Count(a => a.Estado == EstadoAsistencia.Presente),
                g.Count(a => a.Estado == EstadoAsistencia.Falta),
                g.Count(a => a.Estado == EstadoAsistencia.Retardo)))
            .ToList();

        var nombre = string.Join(
            " ",
            new[] { alumno.Nombre, alumno.Apellido1, alumno.Apellido2 }
                .Where(parte => !string.IsNullOrWhiteSpace(parte)));

        return new AlumnoDetalleDto(
            alumno.IdAlumno,
            alumno.Expediente,
            nombre,
            alumno.Curp,
            alumno.Direccion,
            alumno.FechaNacimiento,
            numeroLista,
            $"{alumno.Grado}° {alumno.GrupoNombre}",
            alumno.Ciclo,
            alumno.Profesor,
            actividades,
            examenes,
            porMes);
    }

    private static List<TrabajoAlumnoDto> ConvertirTrabajos(IReadOnlyList<TrabajoAlumnoDato> trabajos, TipoTrabajo tipo)
    {
        return trabajos
            .Where(t => t.Tipo == tipo)
            .Select(t => new TrabajoAlumnoDto(t.Asignatura, t.Nombre, t.Fecha, t.Calificacion))
            .ToList();
    }
}
