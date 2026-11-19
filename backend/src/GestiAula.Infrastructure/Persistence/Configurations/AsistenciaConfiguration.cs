using GestiAula.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestiAula.Infrastructure.Persistence.Configurations;

/// <summary>Configuración EF de la tabla Asistencias.</summary>
public class AsistenciaConfiguration : IEntityTypeConfiguration<Asistencia>
{
    public void Configure(EntityTypeBuilder<Asistencia> builder)
    {
        builder.ToTable("Asistencias");
        builder.HasKey(a => a.IdAsistencia);

        builder.Property(a => a.Fecha).HasColumnType("date");

        // El enum se guarda como texto ("Presente", "Falta", "Retardo"): se lee mejor en la base.
        builder.Property(a => a.Estado).HasConversion<string>().HasMaxLength(10).IsRequired();

        // Un solo registro por alumno y día.
        builder.HasIndex(a => new { a.IdAlumno, a.Fecha }).IsUnique();

        builder.HasOne<Alumno>()
            .WithMany()
            .HasForeignKey(a => a.IdAlumno)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
