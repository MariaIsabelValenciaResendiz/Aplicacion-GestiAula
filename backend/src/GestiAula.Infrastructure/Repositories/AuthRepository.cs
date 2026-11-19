using GestiAula.Application.Common.Interfaces;
using GestiAula.Application.Common.Models;
using GestiAula.Domain.Entities;
using GestiAula.Domain.Enums;
using GestiAula.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GestiAula.Infrastructure.Repositories;

/// <summary>
/// Implementación (con Entity Framework) del contrato IAuthRepository.
/// Antes usaba Dapper sobre las tablas viejas; ahora lee las tablas del modelo EF
/// (Directores, Profesores y Alumnos + CuentasTutor). Solo busca la cuenta;
/// la contraseña se compara con el hash en el Handler del login.
/// </summary>
public class AuthRepository : IAuthRepository
{
    private readonly GestiAulaDbContext _db;

    // El DbContext lo entrega .NET (inyección de dependencias).
    public AuthRepository(GestiAulaDbContext db)
    {
        _db = db;
    }

    public async Task<CuentaAcceso?> BuscarCuentaPorUsuarioAsync(string usuario)
    {
        // 1) ¿Es un director?
        var director = await _db.Set<Director>()
            .AsNoTracking()
            .Where(d => d.NombreUsuario == usuario)
            .Select(d => new CuentaAcceso
            {
                Id = d.Id,
                Nombre = d.Nombre,
                HashContrasena = d.HashContrasena,
                Rol = RolUsuario.Director
            })
            .FirstOrDefaultAsync();
        if (director is not null)
            return director;

        // 2) ¿Es un profesor?
        var profesor = await _db.Set<Profesor>()
            .AsNoTracking()
            .Where(p => p.NombreUsuario == usuario)
            .Select(p => new CuentaAcceso
            {
                Id = p.Id,
                Nombre = p.Nombre,
                HashContrasena = p.HashContrasena,
                Rol = RolUsuario.Profesor
            })
            .FirstOrDefaultAsync();
        if (profesor is not null)
            return profesor;

        // 3) ¿Es un tutor? Entra con el expediente del alumno.
        return await (
            from ct in _db.Set<CuentaTutor>().AsNoTracking()
            join a in _db.Set<Alumno>().AsNoTracking() on ct.IdAlumno equals a.IdAlumno
            where a.Expediente == usuario
            select new CuentaAcceso
            {
                Id = a.IdAlumno,
                Nombre = a.Nombre,
                HashContrasena = ct.PasswordHash,
                Rol = RolUsuario.Tutor
            })
            .FirstOrDefaultAsync();
    }
}