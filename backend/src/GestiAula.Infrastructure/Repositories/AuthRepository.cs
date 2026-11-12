using Dapper;
using GestiAula.Application.Common.Interfaces;
using GestiAula.Application.Common.Models;
using GestiAula.Domain.Enums;

namespace GestiAula.Infrastructure.Repositories;

public class AuthRepository : IAuthRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public AuthRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<CuentaAcceso?> BuscarCuentaPorUsuarioAsync(string usuario)
    {
        using var connection = _connectionFactory.CreateConnection();

        var director = await connection.QuerySingleOrDefaultAsync<CuentaAcceso>(
            """
            SELECT idDir AS Id, nombre AS Nombre, `contraseña` AS HashContrasena
            FROM director
            WHERE nomusu = @usuario
            """,
            new { usuario });
        if (director is not null)
        {
            director.Rol = RolUsuario.Director;
            return director;
        }

        var profesor = await connection.QuerySingleOrDefaultAsync<CuentaAcceso>(
            """
            SELECT idProfe AS Id, Nombre AS Nombre, `Contraseña` AS HashContrasena
            FROM profesor
            WHERE Nomusu = @usuario
            """,
            new { usuario });
        if (profesor is not null)
        {
            profesor.Rol = RolUsuario.Profesor;
            return profesor;
        }

        var tutor = await connection.QuerySingleOrDefaultAsync<CuentaAcceso>(
            """
            SELECT a.idAlumno AS Id, a.nombre AS Nombre, ct.`contraseña` AS HashContrasena
            FROM cuenta_tutor ct
            INNER JOIN alumno a ON a.idAlumno = ct.idAlumno5
            WHERE a.expediente = @usuario
            """,
            new { usuario });
        if (tutor is not null)
        {
            tutor.Rol = RolUsuario.Tutor;
        }

        return tutor;
    }
}