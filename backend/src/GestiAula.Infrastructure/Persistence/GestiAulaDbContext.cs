using GestiAula.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GestiAula.Infrastructure.Persistence;

public class GestiAulaDbContext : DbContext
{
    public GestiAulaDbContext(DbContextOptions<GestiAulaDbContext> opciones)
        : base(opciones)
    {
    }

    public DbSet<Director> Directores => Set<Director>();
    public DbSet<Profesor> Profesores => Set<Profesor>();
    public DbSet<Tutor> Tutores => Set<Tutor>();
    public DbSet<Grupo> Grupos => Set<Grupo>();
    public DbSet<Alumno> Alumnos => Set<Alumno>();
    public DbSet<CuentaTutor> CuentasTutor => Set<CuentaTutor>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(GestiAulaDbContext).Assembly);
    }
}