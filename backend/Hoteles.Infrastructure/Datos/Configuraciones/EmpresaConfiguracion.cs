using Hoteles.Domain.Empresas;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hoteles.Infrastructure.Datos.Configuraciones;

public sealed class EmpresaConfiguracion : IEntityTypeConfiguration<Empresa>
{
    public void Configure(EntityTypeBuilder<Empresa> builder)
    {
        builder.ToTable("empresa");
        builder.Property(x => x.Ruc).HasMaxLength(11).IsFixedLength();
        builder.Property(x => x.RazonSocial).HasMaxLength(200);
        builder.HasIndex(x => x.Ruc).IsUnique();
        builder.HasOne<Cuenta>().WithMany().HasForeignKey(x => x.IdCuenta).OnDelete(DeleteBehavior.Restrict);
        builder.HasAlternateKey(x => new { x.Id, x.IdCuenta });
    }
}
