using GestiAula.Application.Common.Models;
using GestiAula.Domain.Entities;

namespace GestiAula.Application.Common.Interfaces;

public interface IDocenteRepository
{
    // Devuelve el siguiente expediente libre: año actual + consecutivo de 4 dígitos (20260002).
    Task<string> GenerarExpedienteAsync(CancellationToken cancellationToken);

    Task<bool> ExisteCurpAsync(string curp, CancellationToken cancellationToken);

    // Igual que la anterior, pero ignora al propio docente (para cuando se modifica).
    Task<bool> ExisteCurpEnOtroDocenteAsync(string curp, int idDocente, CancellationToken cancellationToken);

    // Guarda el docente y devuelve su Id.
    Task<int> AgregarAsync(Profesor docente, CancellationToken cancellationToken);

    // soloActivos = true deja fuera a los docentes dados de baja.
    Task<IReadOnlyList<DocenteResumen>> ListarAsync(bool soloActivos, CancellationToken cancellationToken);

    // Solo lectura: para mostrar los datos en pantalla.
    Task<DocenteDetalle?> BuscarPorExpedienteAsync(string expediente, CancellationToken cancellationToken);

    // Con seguimiento de EF: para modificar y luego llamar a GuardarCambiosAsync.
    Task<Profesor?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken);

    // Deja "sin asignar" los grupos del docente que están en ciclos no finalizados.
    // No guarda: los cambios se confirman con GuardarCambiosAsync.
    Task LiberarGruposAsync(int idDocente, CancellationToken cancellationToken);

    Task GuardarCambiosAsync(CancellationToken cancellationToken);
}