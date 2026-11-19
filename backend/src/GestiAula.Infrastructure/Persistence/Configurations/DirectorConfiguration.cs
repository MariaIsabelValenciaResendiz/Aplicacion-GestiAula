using GestiAula.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestiAula.Infrastructure.Persistence.Configurations;

public class DirectorConfiguration : IEntityTypeConfiguration<Director>
{
    public void Configure(EntityTypeBuilder<Director> builder)
    {
        builder.ToTable("Directores");
        builder.HasKey(d => d.Id);

        builder.Property(d => d.Nombre).IsRequired().HasMaxLength(40);
        builder.Property(d => d.ApellidoPaterno).IsRequired().HasMaxLength(25);
        builder.Property(d => d.ApellidoMaterno).IsRequired().HasMaxLength(25);
        builder.Property(d => d.Curp).IsRequired().HasMaxLength(20);
        builder.Property(d => d.Correo).IsRequired().HasMaxLength(45);
        builder.Property(d => d.Telefono1).IsRequired().HasMaxLength(16);
        builder.Property(d => d.Telefono2).HasMaxLength(16);
        builder.Property(d => d.NombreUsuario).IsRequired().HasMaxLength(70);
        builder.Property(d => d.HashContrasena).IsRequired().HasMaxLength(255);

        builder.HasIndex(d => d.Curp).IsUnique();
        builder.HasIndex(d => d.NombreUsuario).IsUnique();
    }
}