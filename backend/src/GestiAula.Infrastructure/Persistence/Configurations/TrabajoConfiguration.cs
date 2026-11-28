using GestiAula.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestiAula.Infrastructure.Persistence.Configurations;

/// <summary>Configuración EF de la tabla Trabajos (actividades y exámenes).</summary>
public class TrabajoConfiguration : IEntityTypeConfiguration<Trabajo>
{
    public void Configure(EntityTypeBuilder<Trabajo> builder)
    {
        // Restricción CHECK: la calificación va de 0 a 10.
        builder.ToTable("Trabajos", tabla =>
            tabla.HasCheckConstraint("CK_Trabajos_Calificacion", "Calificacion >= 0 AND Calificacion <= 10"));

        builder.HasKey(t => t.IdTrabajo);

        builder.Property(t => t.Tipo).HasConversion<string>().HasMaxLength(10).IsRequired();
        builder.Property(t => t.Nombre).IsRequired().HasMaxLength(40);
        builder.Property(t => t.Fecha).HasColumnType("date");

        // Hasta 10.00: 4 dígitos en total, 2 decimales.
        builder.Property(t => t.Calificacion).HasPrecision(4, 2);

        // El mismo trabajo no se captura dos veces para el mismo alumno.
        builder.HasIndex(t => new { t.IdAlumno, t.IdAsignatura, t.Tipo, t.Nombre, t.Fecha }).IsUnique();

        builder.HasOne<Alumno>()
            .WithMany()
            .HasForeignKey(t => t.IdAlumno)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Asignatura>()
            .WithMany()
            .HasForeignKey(t => t.IdAsignatura)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
