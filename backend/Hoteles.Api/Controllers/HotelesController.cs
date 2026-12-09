using Hoteles.Application.Comun;
using Hoteles.Application.Empresas;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Hoteles.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/hoteles")]
public sealed class HotelesController(IAppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] ListarHotelesFiltro filtro, ListarHoteles listar, CancellationToken ct) =>
        Ok(await listar.Ejecutar(filtro, ct));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obtener(int id, CancellationToken ct)
    {
        var hotel = await db.Hoteles.AsNoTracking()
            .Where(h => h.Id == id)
            .Select(h => new HotelDto(h.Id, h.IdEmpresa, h.Nombre, h.Direccion, h.Activo))
            .FirstOrDefaultAsync(ct);
        return hotel is null ? NotFound() : Ok(hotel);
    }

    [HttpPost]
    public async Task<IActionResult> Crear(CrearHotelPedido pedido, CrearHotel crear, CancellationToken ct)
    {
        var resultado = await crear.Ejecutar(pedido, ct);
        return resultado.Exito
            ? Created($"/api/hoteles/{resultado.Valor!.Id}", resultado.Valor)
            : Error(resultado);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Editar(int id, EditarHotelPedido pedido, EditarHotel editar, CancellationToken ct)
    {
        var resultado = await editar.Ejecutar(id, pedido, ct);
        return resultado.Exito ? Ok(resultado.Valor) : Error(resultado);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id, CambiarEstadoHotel cambiar, CancellationToken ct) =>
        await cambiar.Ejecutar(id, activo: false, ct) ? NoContent() : NotFound();

    [HttpPost("{id:int}/restablecer")]
    public async Task<IActionResult> Restablecer(int id, CambiarEstadoHotel cambiar, CancellationToken ct) =>
        await cambiar.Ejecutar(id, activo: true, ct) ? NoContent() : NotFound();

    private ObjectResult Error<T>(Resultado<T> resultado) =>
        Problem(title: resultado.Error, statusCode: resultado.Estado,
            extensions: new Dictionary<string, object?> { ["codigo"] = resultado.Codigo });
}
