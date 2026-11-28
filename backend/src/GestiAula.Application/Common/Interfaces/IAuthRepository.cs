using GestiAula.Application.Common.Models;

namespace GestiAula.Application.Common.Interfaces;

public interface IAuthRepository
{
    Task<CuentaAcceso?> BuscarCuentaPorUsuarioAsync(string usuario);
}