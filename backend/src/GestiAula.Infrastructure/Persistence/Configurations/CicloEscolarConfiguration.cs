using GestiAula.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestiAula.Infrastructure.Persistence.Configurations;

public class CicloEscolarConfiguration : IEntityTypeConfiguration<CicloEscolar>
{
    public void Configure(EntityTypeBuilder<CicloEscolar> builder)
    {
        builder.ToTable("CiclosEscolares");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Nombre).IsRequired().HasMaxLength(9);
        builder.Property(c => c.Estado).HasConversion<string>().IsRequired().HasMaxLength(15);
        builder.Property(c => c.FechaInicio).HasColumnType("date");
        builder.Property(c => c.FechaFin).HasColumnType("date");
        builder.Property(c => c.Descripcion).HasMaxLength(300);

        builder.HasIndex(c => c.Nombre).IsUnique();
    }
}