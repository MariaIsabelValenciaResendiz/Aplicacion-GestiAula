namespace GestiAula.Application.Common.Interfaces;

/// <summary>
/// Contrato (Application) de consulta de la matrícula: qué alumnos pertenecen a un grupo.
/// Sirve para comprobar que las calificaciones o la asistencia que llegan son de alumnos del grupo.
/// </summary>
public interface IMatriculaRepository
{
    /// <summary>Ids de los alumnos inscritos en el grupo.</summary>
    Task<IReadOnlySet<int>> ListarIdsAlumnosAsync(int idGrupo, CancellationToken ct);
}
