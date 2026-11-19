using GestiAula.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestiAula.Infrastructure.Persistence.Configurations;

/// <summary>Configuración EF de la tabla Asignaturas.</summary>
public class AsignaturaConfiguration : IEntityTypeConfiguration<Asignatura>
{
    public void Configure(EntityTypeBuilder<Asignatura> builder)
    {
        // Restricción CHECK: los tres porcentajes deben sumar exactamente 100.
        builder.ToTable("Asignaturas", tabla =>
            tabla.HasCheckConstraint(
                "CK_Asignaturas_PorcentajesSuman100",
                "PorcentajeActividades + PorcentajeExamenes + PorcentajeAsistencia = 100"));

        builder.HasKey(a => a.IdAsignatura);

        builder.Property(a => a.Nombre).IsRequired().HasMaxLength(40);
        builder.Property(a => a.PorcentajeActividades).IsRequired();
        builder.Property(a => a.PorcentajeExamenes).IsRequired();
        builder.Property(a => a.PorcentajeAsistencia).IsRequired();

        // Una materia no se repite dentro del mismo grupo.
        builder.HasIndex(a => new { a.IdGrupo, a.Nombre }).IsUnique();

        builder.HasOne<Grupo>()
            .WithMany()
            .HasForeignKey(a => a.IdGrupo)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
