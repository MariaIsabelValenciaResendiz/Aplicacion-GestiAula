using GestiAula.Application.Common.Models;

namespace GestiAula.Application.Common.Interfaces;

public interface IGrupoConsultaRepository
{
    Task<IReadOnlyList<GrupoResumen>> ListarResumenAsync(CancellationToken cancellationToken);
}