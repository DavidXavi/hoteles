using System.ComponentModel.DataAnnotations;
using Hoteles.Domain.Comun;
using Microsoft.EntityFrameworkCore;

namespace Hoteles.Application.Comun;

public sealed record FiltroMaestro(
    string? Texto = null,
    bool? Activo = null,
    [Range(1, int.MaxValue)] int Pagina = 1,
    [Range(1, 100)] int Tamano = 20);

public static class Maestros
{
    public static async Task<Pagina<T>> Paginar<T>(this IQueryable<T> consulta, int pagina, int tamano, CancellationToken ct)
    {
        var total = await consulta.CountAsync(ct);
        var items = await consulta.Skip((pagina - 1) * tamano).Take(tamano).ToListAsync(ct);
        return new Pagina<T>(items, total);
    }

    public static async Task<bool> CambiarEstado<T>(this IAppDbContext db, int id, bool activo, CancellationToken ct)
        where T : class, IActivable
    {
        var entidad = await db.Set<T>().FirstOrDefaultAsync(x => EF.Property<int>(x, "Id") == id, ct);
        if (entidad is null)
            return false;

        if (activo)
            entidad.Restablecer();
        else
            entidad.Desactivar();
        await db.SaveChangesAsync(ct);
        return true;
    }
}
