using Hoteles.Application.Comun;
using Hoteles.Application.Empresas;
using Microsoft.AspNetCore.Mvc;

namespace Hoteles.Api.Controllers;

[Route("api/empresas")]
public sealed class EmpresasController(EmpresasServicio empresas) : ControladorBase
{
    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] FiltroMaestro filtro, CancellationToken ct) =>
        Ok(await empresas.Listar(filtro, ct));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obtener(int id, CancellationToken ct) =>
        await empresas.Obtener(id, ct) is { } empresa ? Ok(empresa) : NotFound();

    [HttpPost]
    public async Task<IActionResult> Crear(CrearEmpresaPedido pedido, CancellationToken ct) =>
        Creado(await empresas.Crear(pedido, ct));

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Editar(int id, EditarEmpresaPedido pedido, CancellationToken ct) =>
        SinContenido(await empresas.Editar(id, pedido, ct));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id, CancellationToken ct) =>
        SinContenido(await empresas.Eliminar(id, ct));

    [HttpPost("{id:int}/restablecer")]
    public async Task<IActionResult> Restablecer(int id, CancellationToken ct) =>
        SinContenido(await empresas.Restablecer(id, ct));
}
