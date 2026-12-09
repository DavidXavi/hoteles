using Hoteles.Application.Comun;
using Hoteles.Infrastructure.Datos;
using Hoteles.Infrastructure.Datos.Interceptores;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Hoteles.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string motor, string cadena)
    {
        services.AddScoped<AuditoriaInterceptor>();
        services.AddDbContext<AppDbContext>((sp, opciones) =>
        {
            switch (motor)
            {
                case "PostgreSql":
                    opciones.UseNpgsql(cadena, x => x.MigrationsAssembly("Hoteles.Migrations.PostgreSql"));
                    EntityFramework.Exceptions.PostgreSQL.ExceptionProcessorExtensions.UseExceptionProcessor(opciones);
                    break;
                case "SqlServer":
                    opciones.UseSqlServer(cadena, x => x.MigrationsAssembly("Hoteles.Migrations.SqlServer"));
                    EntityFramework.Exceptions.SqlServer.ExceptionProcessorExtensions.UseExceptionProcessor(opciones);
                    break;
                default:
                    throw new InvalidOperationException($"Motor de base de datos no soportado: {motor}");
            }
            opciones.UseSnakeCaseNamingConvention();
            opciones.AddInterceptors(sp.GetRequiredService<AuditoriaInterceptor>());
        });

        services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<AppDbContext>());
        return services;
    }
}
