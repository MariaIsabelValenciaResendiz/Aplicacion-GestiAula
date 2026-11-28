using GestiAula.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestiAula.Infrastructure.Persistence.Configurations;

/// <summary>Configuración EF de la tabla CalificacionesFinales (reemplaza a `cursa`).</summary>
public class CalificacionFinalConfiguration : IEntityTypeConfiguration<CalificacionFinal>
{
    public void Configure(EntityTypeBuilder<CalificacionFinal> builder)
    {
        builder.ToTable("CalificacionesFinales", tabla =>
            tabla.HasCheckConstraint("CK_CalificacionesFinales_Calificacion", "Calificacion >= 0 AND Calificacion <= 10"));

        // Llave compuesta: una fila por alumno, asignatura y periodo.
        builder.HasKey(c => new { c.IdAlumno, c.IdAsignatura, c.Periodo });

        builder.Property(c => c.Periodo).IsRequired().HasMaxLength(20);
        builder.Property(c => c.Calificacion).HasPrecision(4, 2);

        builder.HasOne<Alumno>()
            .WithMany()
            .HasForeignKey(c => c.IdAlumno)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Asignatura>()
            .WithMany()
            .HasForeignKey(c => c.IdAsignatura)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
