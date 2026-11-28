using GestiAula.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestiAula.Infrastructure.Persistence.Configurations;

public class AlumnoConfiguration : IEntityTypeConfiguration<Alumno>
{
    public void Configure(EntityTypeBuilder<Alumno> builder)
    {
        builder.ToTable("Alumnos");
        builder.HasKey(a => a.IdAlumno);

        builder.Property(a => a.Expediente).IsRequired().HasMaxLength(10);
        builder.Property(a => a.Nombre).IsRequired().HasMaxLength(40);
        builder.Property(a => a.Apellido1).IsRequired().HasMaxLength(25);
        builder.Property(a => a.Apellido2).IsRequired().HasMaxLength(25);
        builder.Property(a => a.Curp).IsRequired().HasMaxLength(20);
        builder.Property(a => a.Direccion).IsRequired().HasMaxLength(120);
        builder.Property(a => a.FechaNacimiento).HasColumnType("date");

        builder.HasIndex(a => a.Expediente).IsUnique();
        builder.HasIndex(a => a.Curp).IsUnique();

        builder.HasOne<Grupo>()
            .WithMany()
            .HasForeignKey(a => a.IdGrupo)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Tutor>()
            .WithMany()
            .HasForeignKey(a => a.IdTutor)
            .OnDelete(DeleteBehavior.Restrict);
    }
}