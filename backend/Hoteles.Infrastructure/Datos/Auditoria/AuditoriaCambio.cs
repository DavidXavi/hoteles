using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hoteles.Infrastructure.Datos.Auditoria;

public sealed class AuditoriaCambio
{
    public long Id { get; set; }
    public string Entidad { get; set; } = "";
    public string Clave { get; set; } = "";
    public string Accion { get; set; } = "";
    public string Cambios { get; set; } = "";
    public int IdUsuario { get; set; }
    public string? Ip { get; set; }
    public string? TraceId { get; set; }
    public DateTime Fecha { get; set; }
}

public sealed class AuditoriaCambioConfiguracion : IEntityTypeConfiguration<AuditoriaCambio>
{
    public void Configure(EntityTypeBuilder<AuditoriaCambio> builder)
    {
        builder.ToTable("auditoria_cambio");
        builder.Property(x => x.Entidad).HasMaxLength(100);
        builder.Property(x => x.Clave).HasMaxLength(100);
        builder.Property(x => x.Accion).HasMaxLength(10);
        builder.Property(x => x.Ip).HasMaxLength(45);
        builder.Property(x => x.TraceId).HasMaxLength(32);
        builder.HasIndex(x => new { x.Entidad, x.Clave });
    }
}
