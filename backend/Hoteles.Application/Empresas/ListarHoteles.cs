using System.ComponentModel.DataAnnotations;
using Hoteles.Application.Comun;
using Hoteles.Domain.Comun;
using Microsoft.EntityFrameworkCore;

namespace Hoteles.Application.Empresas;

public sealed record ListarHotelesFiltro(
    int? IdEmpresa = null,
    string? Nombre = null,
    bool? Activo = null,
    [Range(1, int.MaxValue)] int Pagina = 1,
    [Range(1, 100)] int Tamano = 20);

public sealed record HotelFila(int Id, int IdEmpresa, string RazonSocial, string Nombre, string Direccion, bool Activo);

public sealed class ListarHoteles(IAppDbContext db) : ICasoDeUso
{
    public async Task<Pagina<HotelFila>> Ejecutar(ListarHotelesFiltro filtro, CancellationToken ct)
    {
        var hoteles = db.Hoteles.AsNoTracking();
        if (filtro.IdEmpresa is int idEmpresa)
            hoteles = hoteles.Where(h => h.IdEmpresa == idEmpresa);
        var nombre = Texto.Linea(filtro.Nombre);
        if (nombre.Length > 0)
            hoteles = hoteles.Where(h => h.Nombre.Contains(nombre));
        if (filtro.Activo is bool activo)
            hoteles = hoteles.Where(h => h.Activo == activo);

        var total = await hoteles.CountAsync(ct);
        var items = await hoteles
            .OrderBy(h => h.Nombre).ThenBy(h => h.Id)
            .Skip((filtro.Pagina - 1) * filtro.Tamano)
            .Take(filtro.Tamano)
            .Join(db.Empresas, h => h.IdEmpresa, e => e.Id,
                (h, e) => new HotelFila(h.Id, h.IdEmpresa, e.RazonSocial, h.Nombre, h.Direccion, h.Activo))
            .ToListAsync(ct);
        return new Pagina<HotelFila>(items, total);
    }
}
