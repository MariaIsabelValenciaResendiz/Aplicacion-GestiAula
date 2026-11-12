using GestiAula.Application.Features.ListarAlumnosPorGrupo;
using GestiAula.Application.Features.RegistrarAlumno;

namespace GestiAula.Application.Common.Interfaces;

/// <summary>
/// Contrato de acceso a datos de alumnos. Application define QUÉ necesita;
/// Infrastructure (AlumnoRepository, con Dapper) define CÓMO se hace con MySQL.
/// Así los Handlers no saben nada de MySQL.
/// </summary>
public interface IAlumnoRepository
{
    // Indica si ya existe un alumno con ese CURP (para no duplicarlo).
    Task<bool> ExistePorCurpAsync(string curp, CancellationToken ct);

    // Alumnos del grupo en orden alfabético, con su número de lista.
    Task<IReadOnlyList<AlumnoListaDto>> ListarPorGrupoAsync(int idGrupo, CancellationToken ct);

    // En UNA transacción (todo o nada): genera el expediente, guarda al tutor,
    // al alumno y su cuenta de acceso. Si algo falla, no se guarda nada.
    Task<ResultadoInscripcion> InscribirAsync(NuevaInscripcion datos, CancellationToken ct);
}