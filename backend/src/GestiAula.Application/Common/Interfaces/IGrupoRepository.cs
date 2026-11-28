using GestiAula.Application.Features.ListarGruposDelProfesor;

namespace GestiAula.Application.Common.Interfaces;

/// <summary>
/// Contrato de acceso a datos de grupos.
/// Está separado del de alumnos para que cada interfaz tenga una sola razón de cambiar
/// (principio de responsabilidad única de SOLID).
/// </summary>
public interface IGrupoRepository
{
    // Indica si el grupo está asignado a ese profesor.
    // Impide que un profesor registre alumnos en un grupo que no es suyo.
    Task<bool> PerteneceAProfesorAsync(int idGrupo, int idProfesor, CancellationToken ct);

    // Grupos asignados al profesor, para el selector de la pantalla.
    Task<IReadOnlyList<GrupoDto>> ListarPorProfesorAsync(int idProfesor, CancellationToken ct);
}