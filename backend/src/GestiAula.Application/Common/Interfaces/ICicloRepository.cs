using GestiAula.Application.Common.Models;
using GestiAula.Domain.Entities;
using GestiAula.Domain.Enums;

namespace GestiAula.Application.Common.Interfaces;

public interface ICicloRepository
{
    // Busca por Id o por texto del nombre (por ejemplo "2026") y filtra por estado. Ambos son opcionales.
    Task<IReadOnlyList<CicloResumen>> ListarAsync(
        string? busqueda,
        EstadoCiclo? estado,
        CancellationToken cancellationToken);

    // Solo lectura: para mostrar el detalle.
    Task<CicloDetalle?> ObtenerDetalleAsync(int id, CancellationToken cancellationToken);

    // Con seguimiento de EF: para modificar y luego llamar a GuardarCambiosAsync.
    Task<CicloEscolar?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken);

    Task<bool> ExisteNombreAsync(string nombre, CancellationToken cancellationToken);

    Task<bool> HayCicloEnCursoAsync(CancellationToken cancellationToken);

    // Guarda el ciclo y, si se pide, copia los grupos del ciclo anterior. Devuelve cuántos grupos copió.
    Task<int> CrearAsync(
        CicloEscolar ciclo,
        bool copiarGruposDelCicloAnterior,
        CancellationToken cancellationToken);

    Task GuardarCambiosAsync(CancellationToken cancellationToken);
}