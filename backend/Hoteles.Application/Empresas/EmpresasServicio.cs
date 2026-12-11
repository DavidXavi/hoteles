using System.ComponentModel.DataAnnotations;
using Hoteles.Application.Comun;
using Hoteles.Domain.Comun;
using Hoteles.Domain.Empresas;
using Microsoft.EntityFrameworkCore;

namespace Hoteles.Application.Empresas;

public sealed record EmpresaDto(int Id, string Ruc, string RazonSocial, bool Activo, int Hoteles);

public sealed record CrearEmpresaPedido(
    [Required, StringLength(11, MinimumLength = 11)] string Ruc,
    [Required, StringLength(200)] string RazonSocial);

public sealed record EditarEmpresaPedido([Required, StringLength(200)] string RazonSocial);

public sealed class EmpresasServicio(IAppDbContext db, IUsuarioActual usuario) : ICasoDeUso
{
    public Task<Pagina<EmpresaDto>> Listar(FiltroMaestro filtro, CancellationToken ct)
    {
        var empresas = db.Empresas.AsNoTracking();
        var texto = Texto.Linea(filtro.Texto);
        if (texto.Length > 0)
            empresas = empresas.Where(e => e.RazonSocial.Contains(texto) || e.Ruc == texto);
        if (filtro.Activo is bool activo)
            empresas = empresas.Where(e => e.Activo == activo);

        return Proyectar(empresas.OrderBy(e => e.RazonSocial).ThenBy(e => e.Id))
            .Paginar(filtro.Pagina, filtro.Tamano, ct);
    }

    public Task<EmpresaDto?> Obtener(int id, CancellationToken ct) =>
        Proyectar(db.Empresas.AsNoTracking().Where(e => e.Id == id)).FirstOrDefaultAsync(ct);

    public async Task<Resultado<int>> Crear(CrearEmpresaPedido pedido, CancellationToken ct)
    {
        var empresa = new Empresa(usuario.IdCuenta, pedido.Ruc, pedido.RazonSocial);
        if (await db.Empresas.AnyAsync(e => e.Ruc == empresa.Ruc, ct))
            return Resultado.Conflicto<int>($"Ya registraste el RUC {empresa.Ruc}.", "ruc_duplicado");

        db.Empresas.Add(empresa);
        await db.SaveChangesAsync(ct);
        return Resultado.Ok(empresa.Id);
    }

    public async Task<Resultado<int>> Editar(int id, EditarEmpresaPedido pedido, CancellationToken ct)
    {
        var empresa = await db.Empresas.FirstOrDefaultAsync(e => e.Id == id, ct);
        if (empresa is null)
            return Resultado.NoEncontrado<int>("La empresa no existe.");

        empresa.Editar(pedido.RazonSocial);
        await db.SaveChangesAsync(ct);
        return Resultado.Ok(id);
    }

    public async Task<Resultado<int>> Eliminar(int id, CancellationToken ct)
    {
        if (await db.Hoteles.AnyAsync(h => h.IdEmpresa == id && h.Activo, ct))
            return Resultado.Conflicto<int>("La empresa tiene hoteles activos. Elimínalos primero.", "empresa_en_uso");

        return await db.CambiarEstado<Empresa>(id, activo: false, ct)
            ? Resultado.Ok(id)
            : Resultado.NoEncontrado<int>("La empresa no existe.");
    }

    public Task<bool> Restablecer(int id, CancellationToken ct) => db.CambiarEstado<Empresa>(id, activo: true, ct);

    private IQueryable<EmpresaDto> Proyectar(IQueryable<Empresa> empresas) =>
        empresas.Select(e => new EmpresaDto(
            e.Id, e.Ruc, e.RazonSocial, e.Activo,
            db.Hoteles.Count(h => h.IdEmpresa == e.Id && h.Activo)));
}
