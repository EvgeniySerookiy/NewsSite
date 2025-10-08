using System.Data;
using NewsSite.Interfaces;
using Npgsql;

namespace NewsSite.Data;

public class SqlConnectionFactory(string connectionString) : ISqlConnectionFactory
{
    public IDbConnection Connection()
    {
        var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        return connection;
    }
}