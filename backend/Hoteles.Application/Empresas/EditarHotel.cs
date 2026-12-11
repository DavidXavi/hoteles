using System.ComponentModel.DataAnnotations;
using Hoteles.Application.Comun;
using Hoteles.Domain.Comun;
using Microsoft.EntityFrameworkCore;

namespace Hoteles.Application.Empresas;

public sealed record EditarHotelPedido(
    [Required, StringLength(150)] string Nombre,
    [Required, StringLength(250)] string Direccion);

public sealed class EditarHotel(IAppDbContext db) : ICasoDeUso
{
    public async Task<Resultado<HotelDto>> Ejecutar(int id, EditarHotelPedido pedido, CancellationToken ct)
    {
        var hotel = await db.Hoteles.FirstOrDefaultAsync(h => h.Id == id, ct);
        if (hotel is null)
            return Resultado.NoEncontrado<HotelDto>("El hotel no existe.");

        var nombre = Texto.Linea(pedido.Nombre);
        if (await db.Hoteles.AnyAsync(h => h.Id != id && h.Nombre == nombre, ct))
            return Resultado.Conflicto<HotelDto>($"Ya existe un hotel llamado {nombre}.", "hotel_duplicado");

        hotel.Editar(nombre, pedido.Direccion);
        await db.SaveChangesAsync(ct);
        return Resultado.Ok(new HotelDto(hotel.Id, hotel.IdEmpresa, hotel.Nombre, hotel.Direccion, hotel.Activo));
    }
}
