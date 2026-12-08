using Hoteles.Application.Comun;
using Hoteles.Infrastructure.Datos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Hoteles.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string motor, string cadena)
    {
        services.AddDbContext<AppDbContext>(opciones =>
        {
            switch (motor)
            {
                case "PostgreSql":
                    opciones.UseNpgsql(cadena, x => x.MigrationsAssembly("Hoteles.Migrations.PostgreSql"));
                    break;
                case "SqlServer":
                    opciones.UseSqlServer(cadena, x => x.MigrationsAssembly("Hoteles.Migrations.SqlServer"));
                    break;
                default:
                    throw new InvalidOperationException($"Motor de base de datos no soportado: {motor}");
            }
            opciones.UseSnakeCaseNamingConvention();
        });

        services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<AppDbContext>());
        return services;
    }
}
