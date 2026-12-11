using System.ComponentModel.DataAnnotations;
using Hoteles.Application.Comun;
using Hoteles.Domain.Comun;
using Hoteles.Domain.Empresas;
using Microsoft.EntityFrameworkCore;

namespace Hoteles.Application.Empresas;

public sealed record CrearHotelPedido(
    [Range(1, int.MaxValue)] int IdEmpresa,
    [Required, StringLength(150)] string Nombre,
    [Required, StringLength(250)] string Direccion);

public sealed record HotelDto(int Id, int IdEmpresa, string Nombre, string Direccion, bool Activo);

public sealed class CrearHotel(IAppDbContext db, IUsuarioActual usuario) : ICasoDeUso
{
    public async Task<Resultado<HotelDto>> Ejecutar(CrearHotelPedido pedido, CancellationToken ct)
    {
        var empresa = await db.Empresas
            .FirstOrDefaultAsync(e => e.Id == pedido.IdEmpresa && e.IdCuenta == usuario.IdCuenta, ct);
        if (empresa is null)
            return Resultado.NoEncontrado<HotelDto>("La empresa no existe.");

        var nombre = Texto.Linea(pedido.Nombre);
        if (await db.Hoteles.AnyAsync(h => h.IdCuenta == usuario.IdCuenta && h.Nombre == nombre, ct))
            return Resultado.Conflicto<HotelDto>($"Ya existe un hotel llamado {nombre}.", "hotel_duplicado");

        var hotel = new Hotel(empresa, nombre, pedido.Direccion);
        db.Hoteles.Add(hotel);
        await db.SaveChangesAsync(ct);
        return Resultado.Ok(new HotelDto(hotel.Id, hotel.IdEmpresa, hotel.Nombre, hotel.Direccion, hotel.Activo));
    }
}
