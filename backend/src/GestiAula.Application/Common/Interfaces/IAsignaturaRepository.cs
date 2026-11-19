using GestiAula.Application.Features.ListarAsignaturasPorGrupo;
using GestiAula.Domain.Entities;

namespace GestiAula.Application.Common.Interfaces;

/// <summary>
/// Contrato (Application) de acceso a datos de asignaturas.
/// Lo implementa Infrastructure con Entity Framework; los Handlers solo conocen esta interfaz.
/// </summary>
public interface IAsignaturaRepository
{
    /// <summary>Indica si el grupo ya tiene una materia con ese nombre.</summary>
    Task<bool> ExisteNombreEnGrupoAsync(int idGrupo, string nombre, CancellationToken ct);

    /// <summary>Guarda la asignatura y devuelve el id que le asignó la base de datos.</summary>
    Task<int> AgregarAsync(Asignatura asignatura, CancellationToken ct);

    /// <summary>Lista las asignaturas de un grupo, ordenadas por nombre.</summary>
    Task<IReadOnlyList<AsignaturaDto>> ListarPorGrupoAsync(int idGrupo, CancellationToken ct);

    /// <summary>Devuelve el grupo al que pertenece una asignatura, o null si no existe.</summary>
    Task<int?> ObtenerIdGrupoAsync(int idAsignatura, CancellationToken ct);
}
