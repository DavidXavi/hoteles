
using System.Reflection;
using Hoteles.Application.Comun;
using Hoteles.Domain.Comun;
using Hoteles.Domain.Empresas;
using Microsoft.EntityFrameworkCore;

namespace Hoteles.Infrastructure.Datos;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options, IUsuarioActual usuario) : DbContext(options), IAppDbContext
{
    public DbSet<Cuenta> Cuentas => Set<Cuenta>();
    public DbSet<Empresa> Empresas => Set<Empresa>();
    public DbSet<Hotel> Hoteles => Set<Hotel>();

    private int IdCuentaActual => usuario.IdCuenta;

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        if (Database.IsNpgsql())
            configurationBuilder.Properties<string>().UseCollation("sin_mayusculas");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        if (Database.IsNpgsql())
            modelBuilder.HasCollation("sin_mayusculas", locale: "und-u-ks-level2", provider: "icu", deterministic: false);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        var filtrar = typeof(AppDbContext).GetMethod(nameof(FiltrarPorCuenta), BindingFlags.NonPublic | BindingFlags.Instance)!;
        foreach (var tipo in modelBuilder.Model.GetEntityTypes().Where(t => typeof(IPerteneceACuenta).IsAssignableFrom(t.ClrType)))
            filtrar.MakeGenericMethod(tipo.ClrType).Invoke(this, [modelBuilder]);
    }

    private void FiltrarPorCuenta<T>(ModelBuilder modelBuilder) where T : class, IPerteneceACuenta
        => modelBuilder.Entity<T>().HasQueryFilter(x => x.IdCuenta == IdCuentaActual);
}
