using Dapper;
using GestiAula.Application.Common.Interfaces;
using GestiAula.Application.Features.ListarGruposDelProfesor;

namespace GestiAula.Infrastructure.Repositories;

/// <summary>
/// Implementación (con Dapper y MySQL) del contrato IGrupoRepository.
/// </summary>
public class GrupoRepository : IGrupoRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    // La fábrica de conexiones la entrega .NET (inyección de dependencias).
    public GrupoRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<bool> PerteneceAProfesorAsync(int idGrupo, int idProfesor, CancellationToken ct)
    {
        // idProfe1 es la columna de grupo que guarda a su profesor.
        const string sql = "SELECT COUNT(1) FROM grupo WHERE idGrupo = @idGrupo AND idProfe1 = @idProfesor";

        using var connection = _connectionFactory.CreateConnection();
        connection.Open();

        var total = await connection.ExecuteScalarAsync<int>(
            new CommandDefinition(sql, new { idGrupo, idProfesor }, cancellationToken: ct));

        return total > 0;
    }

    public async Task<IReadOnlyList<GrupoDto>> ListarPorProfesorAsync(int idProfesor, CancellationToken ct)
    {
        // Los alias (AS IdGrupo...) hacen que cada columna llene la propiedad del DTO.
        const string sql = @"SELECT idGrupo AS IdGrupo, grado AS Grado, nombre AS Nombre
                             FROM grupo
                             WHERE idProfe1 = @idProfesor
                             ORDER BY grado, nombre";

        using var connection = _connectionFactory.CreateConnection();
        connection.Open();

        var grupos = await connection.QueryAsync<GrupoDto>(
            new CommandDefinition(sql, new { idProfesor }, cancellationToken: ct));

        return grupos.ToList();
    }
}