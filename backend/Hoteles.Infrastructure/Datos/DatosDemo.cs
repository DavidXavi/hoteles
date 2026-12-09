using Hoteles.Domain.Empresas;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Hoteles.Infrastructure.Datos;

public static class DatosDemo
{
    public static async Task CargarAsync(IServiceProvider servicios, CancellationToken ct = default)
    {
        await using var alcance = servicios.CreateAsyncScope();
        var db = alcance.ServiceProvider.GetRequiredService<AppDbContext>();
        if (await db.Cuentas.AnyAsync(ct))
            return;

        var cuenta = new Cuenta("Hoteles Demo");
        db.Cuentas.Add(cuenta);
        await db.SaveChangesAsync(ct);

        var lima = new Empresa(cuenta.Id, "20100000009", "Hoteles Demo S.A.C.");
        var cusco = new Empresa(cuenta.Id, "20200000006", "Turismo Andino Demo E.I.R.L.");
        db.Empresas.AddRange(lima, cusco);
        await db.SaveChangesAsync(ct);

        db.Hoteles.AddRange(
            new Hotel(lima, "Hotel Centro", "Av. Abancay 123, Lima"),
            new Hotel(lima, "Hotel Miraflores", "Av. Larco 456, Miraflores"),
            new Hotel(cusco, "Hotel Cusco", "Calle Plateros 5, Cusco"));
        await db.SaveChangesAsync(ct);
    }
}
