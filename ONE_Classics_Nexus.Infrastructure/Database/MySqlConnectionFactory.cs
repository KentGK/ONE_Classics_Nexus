using Microsoft.Extensions.Configuration;
using MySqlConnector;
using System.Data;

namespace ONE_Classics_Nexus.Infrastructure.Database;

public sealed class MySqlConnectionFactory : IDbConnectionFactory
{
    private readonly string _connectionString;

    public MySqlConnectionFactory(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");
    }

    public MySqlConnection Create()
    {
        return new MySqlConnection(_connectionString);
    }
<<<<<<< HEAD

    public async Task<IDbConnection> CreateOpenConnectionAsync(CancellationToken cancellationToken = default)
    {
        var connection = Create();
        try
        {
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            return connection;
        }
        catch
        {
            await connection.DisposeAsync().ConfigureAwait(false);
            throw;
        }
    }
}
=======
}
>>>>>>> upgrade-to-NET8-1
