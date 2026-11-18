using GestiAula.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestiAula.Infrastructure.Persistence.Configurations;

public class TutorConfiguration : IEntityTypeConfiguration<Tutor>
{
    public void Configure(EntityTypeBuilder<Tutor> builder)
    {
        builder.ToTable("Tutores");
        builder.HasKey(t => t.IdTutor);

        builder.Property(t => t.Nombre).IsRequired().HasMaxLength(40);
        builder.Property(t => t.Apellido1).IsRequired().HasMaxLength(25);
        builder.Property(t => t.Apellido2).IsRequired().HasMaxLength(25);
        builder.Property(t => t.Curp).IsRequired().HasMaxLength(20);
        builder.Property(t => t.Telefono1).IsRequired().HasMaxLength(16);
        builder.Property(t => t.Telefono2).HasMaxLength(16);
        builder.Property(t => t.Direccion).IsRequired().HasMaxLength(200);
    }
}