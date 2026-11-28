using GestiAula.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestiAula.Infrastructure.Persistence.Configurations;

public class GrupoConfiguration : IEntityTypeConfiguration<Grupo>
{
    public void Configure(EntityTypeBuilder<Grupo> builder)
    {
        builder.ToTable("Grupos");
        builder.HasKey(g => g.Id);

        builder.Property(g => g.Nombre).IsRequired().HasMaxLength(2);
        builder.Property(g => g.Grado).IsRequired().HasMaxLength(2);

        builder.HasOne(g => g.Director)
            .WithMany()
            .HasForeignKey(g => g.DirectorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(g => g.Profesor)
            .WithMany()
            .HasForeignKey(g => g.ProfesorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(g => g.CicloEscolar)
            .WithMany()
            .HasForeignKey(g => g.CicloEscolarId)
            .OnDelete(DeleteBehavior.Restrict);

        // No se repite el mismo grupo (por ejemplo 1° A) dentro de un ciclo.
        builder.HasIndex(g => new { g.CicloEscolarId, g.Grado, g.Nombre }).IsUnique();
    }
}