using Hoteles.Domain.Empresa;
using Hoteles.Domain.Empresas;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hoteles.Infrastructure.Datos.Configuraciones;

public sealed class HotelConfiguracion : IEntityTypeConfiguration<Hotel>
{
    public void Configure(EntityTypeBuilder<Hotel> builder)
    {
        builder.ToTable("hotel");
        builder.Property(x => x.Nombre).HasMaxLength(150);
        builder.Property(x => x.Direccion).HasMaxLength(250);
        builder.HasOne<Empresa>().WithMany().HasForeignKey(x => x.IdEmpresa).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.IdEmpresa, x.Nombre }).IsUnique();
    }
}
