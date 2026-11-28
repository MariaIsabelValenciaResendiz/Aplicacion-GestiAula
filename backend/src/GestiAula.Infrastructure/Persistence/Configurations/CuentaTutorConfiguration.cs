using GestiAula.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestiAula.Infrastructure.Persistence.Configurations;

public class CuentaTutorConfiguration : IEntityTypeConfiguration<CuentaTutor>
{
    public void Configure(EntityTypeBuilder<CuentaTutor> builder)
    {
        builder.ToTable("CuentasTutor");
        builder.HasKey(c => c.IdCuentaTutor);

        builder.Property(c => c.PasswordHash).IsRequired().HasMaxLength(255);

        builder.HasIndex(c => c.IdAlumno).IsUnique();

        builder.HasOne<Alumno>()
            .WithMany()
            .HasForeignKey(c => c.IdAlumno)
            .OnDelete(DeleteBehavior.Restrict);
    }
}