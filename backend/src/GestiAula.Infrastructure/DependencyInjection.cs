using GestiAula.Application.Common.Interfaces;
using GestiAula.Infrastructure.Persistence;
using GestiAula.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

namespace Microsoft.Extensions.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string cadenaConexion,
        OpcionesJwt opcionesJwt)
    {
        services.AddDbContext<GestiAulaDbContext>(opciones =>
            opciones.UseMySql(cadenaConexion, new MySqlServerVersion(new Version(8, 0, 0))));

        services.AddSingleton(opcionesJwt);
        services.AddSingleton<IGeneradorToken, GeneradorTokenJwt>();

        return services;
    }
}