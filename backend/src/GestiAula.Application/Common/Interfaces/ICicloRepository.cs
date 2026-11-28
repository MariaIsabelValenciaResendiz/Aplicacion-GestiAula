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

    // Devuelve el nombre de un ciclo cuyas fechas se traslapan con el rango dado (o null si no hay).
    // Un traslape incluye fechas idénticas. excluirId permite ignorar al ciclo que se está modificando.
    Task<string?> BuscarCicloTraslapadoAsync(
        DateTime fechaInicio,
        DateTime fechaFin,
        int excluirId,
        CancellationToken cancellationToken);

    Task<bool> HayCicloEnCursoAsync(CancellationToken cancellationToken);

    // Guarda el ciclo y, si se pide, copia los grupos del ciclo anterior. Devuelve cuántos grupos copió.
    Task<int> CrearAsync(
        CicloEscolar ciclo,
        bool copiarGruposDelCicloAnterior,
        CancellationToken cancellationToken);

    // Sube de grado a los alumnos del ciclo anterior: el de 1° A pasa al 2° A de este ciclo, y así
    // hasta 5°. Si el grupo de destino no existe en este ciclo, lo crea. Los de 6° no pasan a ningún
    // grupo (egresan). Todo ocurre en una transacción (junto con los cambios pendientes del ciclo):
    // o se guarda completo o no se guarda nada. Devuelve cuántos alumnos movió.
    Task<int> PromoverAlumnosAsync(int cicloId, CancellationToken cancellationToken);

    Task GuardarCambiosAsync(CancellationToken cancellationToken);
}
