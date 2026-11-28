using GestiAula.Application.Common.Interfaces;
using MediatR;

namespace GestiAula.Application.Features.Alumnos.BuscarAlumnos;

public class BuscarAlumnosQueryHandler
    : IRequestHandler<BuscarAlumnosQuery, IReadOnlyList<AlumnoBusquedaDto>>
{
    private const int Limite = 50;
    private const int LongitudMaxima = 100;

    private readonly IBusquedaAlumnoRepository _alumnos;

    public BuscarAlumnosQueryHandler(IBusquedaAlumnoRepository alumnos)
    {
        _alumnos = alumnos;
    }

    public async Task<IReadOnlyList<AlumnoBusquedaDto>> Handle(
        BuscarAlumnosQuery request,
        CancellationToken cancellationToken)
    {
        var texto = (request.Busqueda ?? string.Empty).Trim();
        if (texto.Length > LongitudMaxima)
        {
            texto = texto[..LongitudMaxima];
        }

        // "maria valencia" busca alumnos que tengan las dos palabras en su nombre o apellidos.
        var terminos = texto.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        var alumnos = await _alumnos.BuscarAsync(terminos, Limite, cancellationToken);

        return alumnos
            .Select(a => new AlumnoBusquedaDto(
                a.IdAlumno,
                a.Expediente,
                string.Join(" ", new[] { a.Nombre, a.Apellido1, a.Apellido2 }.Where(p => !string.IsNullOrWhiteSpace(p))),
                $"{a.Grado}° {a.GrupoNombre}",
                a.Ciclo))
            .ToList();
    }
}
