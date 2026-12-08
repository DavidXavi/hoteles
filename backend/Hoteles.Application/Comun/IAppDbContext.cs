using Hoteles.Domain.Empresas;
using Microsoft.EntityFrameworkCore;

namespace Hoteles.Application.Comun;

public interface IAppDbContext
{
    DbSet<Cuenta> Cuentas { get; }
    DbSet<Empresa> Empresas { get; }
    DbSet<Hotel> Hoteles { get; }
    DbSet<T> Set<T>() where T : class;
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
