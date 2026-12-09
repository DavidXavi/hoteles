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
    public async Task<IActionResult> Listar(CancellationToken ct) =>
        Ok(await db.Hoteles.AsNoTracking().Select(h => new { h.Id, h.Nombre, h.Direccion }).ToListAsync(ct));

    [HttpPost]
    public async Task<IActionResult> Crear(CrearHotelPedido pedido, CrearHotel crear, CancellationToken ct)
    {
        var resultado = await crear.Ejecutar(pedido, ct);
        return resultado.Exito
            ? Created($"/api/hoteles/{resultado.Valor!.Id}", resultado.Valor)
            : Problem(title: resultado.Error, statusCode: resultado.Estado,
                extensions: new Dictionary<string, object?> { ["codigo"] = resultado.Codigo });
    }
}
