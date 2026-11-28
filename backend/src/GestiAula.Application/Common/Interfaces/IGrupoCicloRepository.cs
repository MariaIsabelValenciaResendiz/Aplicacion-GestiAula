using GestiAula.Application.Common.Models;
using GestiAula.Domain.Entities;

namespace GestiAula.Application.Common.Interfaces;

public interface IGrupoCicloRepository
{
    Task<IReadOnlyList<GrupoCicloResumen>> ListarPorCicloAsync(int cicloId, CancellationToken cancellationToken);

    // Con seguimiento de EF y con su ciclo cargado: para asignar docente y luego guardar.
    Task<Grupo?> ObtenerConCicloAsync(int grupoId, CancellationToken cancellationToken);

    Task GuardarCambiosAsync(CancellationToken cancellationToken);
}