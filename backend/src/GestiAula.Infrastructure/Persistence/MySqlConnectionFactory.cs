using System.Data;
using GestiAula.Application.Common.Interfaces;
using MySqlConnector;

namespace GestiAula.Infrastructure.Persistence;

public class MySqlConnectionFactory : IDbConnectionFactory
{
    private readonly string _connectionString;

    public MySqlConnectionFactory(string connectionString)
    {
        _connectionString = connectionString;
    }

    public IDbConnection CreateConnection()
    {
        return new MySqlConnection(_connectionString);
    }
}