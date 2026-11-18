using GestiAula.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestiAula.Infrastructure.Persistence.Configurations;

public class ProfesorConfiguration : IEntityTypeConfiguration<Profesor>
{
    public void Configure(EntityTypeBuilder<Profesor> builder)
    {
        builder.ToTable("Profesores");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Nombre).IsRequired().HasMaxLength(40);
        builder.Property(p => p.ApellidoPaterno).IsRequired().HasMaxLength(25);
        builder.Property(p => p.ApellidoMaterno).IsRequired().HasMaxLength(25);
        builder.Property(p => p.Curp).IsRequired().HasMaxLength(20);
        builder.Property(p => p.Correo).IsRequired().HasMaxLength(45);
        builder.Property(p => p.Telefono1).IsRequired().HasMaxLength(16);
        builder.Property(p => p.Telefono2).HasMaxLength(16);
        builder.Property(p => p.NombreUsuario).IsRequired().HasMaxLength(70);
        builder.Property(p => p.HashContrasena).IsRequired().HasMaxLength(255);

        builder.HasIndex(p => p.Curp).IsUnique();
        builder.HasIndex(p => p.NombreUsuario).IsUnique();

        builder.HasOne(p => p.Director)
            .WithMany()
            .HasForeignKey(p => p.DirectorId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}