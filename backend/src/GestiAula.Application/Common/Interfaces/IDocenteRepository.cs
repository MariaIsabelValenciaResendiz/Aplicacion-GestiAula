using GestiAula.Application.Common.Models;
using GestiAula.Domain.Entities;

namespace GestiAula.Application.Common.Interfaces;

public interface IDocenteRepository
{
    // Devuelve el siguiente expediente libre: año actual + consecutivo de 4 dígitos (20260002).
    Task<string> GenerarExpedienteAsync(CancellationToken cancellationToken);

    Task<bool> ExisteCurpAsync(string curp, CancellationToken cancellationToken);

    // Guarda el docente y devuelve su Id.
    Task<int> AgregarAsync(Profesor docente, CancellationToken cancellationToken);

    Task<IReadOnlyList<DocenteResumen>> ListarAsync(CancellationToken cancellationToken);
}