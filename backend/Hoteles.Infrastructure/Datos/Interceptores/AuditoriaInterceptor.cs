using System.Text.Json;
using Hoteles.Application.Comun;
using Hoteles.Domain.Comun;
using Hoteles.Infrastructure.Datos.Auditoria;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Hoteles.Infrastructure.Datos.Interceptores;

public sealed class AuditoriaInterceptor(IContextoAuditoria contexto, TimeProvider reloj) : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        Aplicar(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        Aplicar(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void Aplicar(DbContext? db)
    {
        if (db is null)
            return;

        var datos = contexto.Actual();
        var ahora = reloj.GetUtcNow().UtcDateTime;
        var historial = new List<AuditoriaCambio>();

        foreach (var e in db.ChangeTracker.Entries<EntidadAuditable>())
        {
            switch (e.State)
            {
                case EntityState.Added:
                    e.Entity.UsuarioCrea = datos.IdUsuario;
                    e.Entity.FechaCrea = ahora;
                    break;
                case EntityState.Modified:
                    e.Entity.UsuarioEdita = datos.IdUsuario;
                    e.Entity.FechaEdita = ahora;
                    e.Property(x => x.UsuarioCrea).IsModified = false;
                    e.Property(x => x.FechaCrea).IsModified = false;
                    historial.Add(Cambio(e, "editar", datos, ahora));
                    break;
                case EntityState.Deleted:
                    historial.Add(Cambio(e, "eliminar", datos, ahora));
                    break;
            }
        }

        db.Set<AuditoriaCambio>().AddRange(historial);
    }

    private static AuditoriaCambio Cambio(EntityEntry e, string accion, DatosAuditoria datos, DateTime ahora)
    {
        var propiedades = e.Properties
            .Where(p => accion == "eliminar" || (p.IsModified && !Equals(p.OriginalValue, p.CurrentValue)))
            .Where(p => p.Metadata.Name is not (nameof(EntidadAuditable.UsuarioEdita) or nameof(EntidadAuditable.FechaEdita)))
            .ToDictionary(p => p.Metadata.Name, p => new { antes = p.OriginalValue, despues = accion == "eliminar" ? null : p.CurrentValue });

        return new AuditoriaCambio
        {
            Entidad = e.Metadata.ClrType.Name,
            Clave = string.Join(",", e.Properties.Where(p => p.Metadata.IsPrimaryKey()).Select(p => p.CurrentValue)),
            Accion = accion,
            Cambios = JsonSerializer.Serialize(propiedades),
            IdUsuario = datos.IdUsuario,
            Ip = datos.Ip,
            TraceId = datos.TraceId,
            Fecha = ahora,
        };
    }
}
