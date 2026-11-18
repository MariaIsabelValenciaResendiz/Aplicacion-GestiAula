using GestiAula.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Microsoft.Extensions.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string cadenaConexion)
    {
        services.AddDbContext<GestiAulaDbContext>(opciones =>
            opciones.UseMySql(cadenaConexion, new MySqlServerVersion(new Version(8, 0, 0))));

        return services;
    }
}