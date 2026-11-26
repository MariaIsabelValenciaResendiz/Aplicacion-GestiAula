using GestiAula.Application.Common.Interfaces;
using GestiAula.Application.Common.Models;
using GestiAula.Domain.Enums;
using GestiAula.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GestiAula.Infrastructure.Repositories;

public class AuthRepository : IAuthRepository
{
    private readonly GestiAulaDbContext _contexto;

    public AuthRepository(GestiAulaDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<CuentaAcceso?> BuscarCuentaPorUsuarioAsync(string usuario)
    {
        var director = await _contexto.Directores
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
        {
            return director;
        }

        var profesor = await _contexto.Profesores
            .AsNoTracking()
            .Where(p => p.NombreUsuario == usuario && p.Activo)
            .Select(p => new CuentaAcceso
            {
                Id = p.Id,
                Nombre = p.Nombre,
                HashContrasena = p.HashContrasena,
                Rol = RolUsuario.Profesor
            })
            .FirstOrDefaultAsync();

        if (profesor is not null)
        {
            return profesor;
        }

        return await (
            from cuenta in _contexto.CuentasTutor.AsNoTracking()
            join alumno in _contexto.Alumnos.AsNoTracking()
                on cuenta.IdAlumno equals alumno.IdAlumno
            where alumno.Expediente == usuario
            select new CuentaAcceso
            {
                Id = alumno.IdAlumno,
                Nombre = alumno.Nombre,
                HashContrasena = cuenta.PasswordHash,
                Rol = RolUsuario.Tutor
            })
            .FirstOrDefaultAsync();
    }
}