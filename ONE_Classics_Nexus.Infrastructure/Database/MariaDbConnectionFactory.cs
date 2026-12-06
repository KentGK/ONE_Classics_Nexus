using Microsoft.Extensions.Configuration;
using MySqlConnector;

namespace ONE_Classics_Nexus.Infrastructure.Database;

public sealed class MariaDbConnectionFactory
{
    private readonly string _connectionString;

    public MariaDbConnectionFactory(IConfiguration configuration)
    {
        var configured = configuration.GetConnectionString("MariaDb");
        var defaultConnection = configuration.GetConnectionString("DefaultConnection");

        _connectionString = !string.IsNullOrWhiteSpace(configured)
            ? configured
            : !string.IsNullOrWhiteSpace(defaultConnection)
                ? defaultConnection
                : throw new InvalidOperationException("Connection string 'MariaDb' or 'DefaultConnection' was not found.");
    }

    public MySqlConnection Create()
    {
        return new MySqlConnection(_connectionString);
    }
<<<<<<< HEAD
}
=======

    private static string BuildDefaultConnectionString()
    {
        var builder = new MySqlConnectionStringBuilder
        {
            Server = "localhost",
            Port = 3309,
            Database = "one_classics_nexus",
            UserID = "root",
            Password = "KentK1015",

            // Recommended settings
            AllowUserVariables = true,
            SslMode = MySqlSslMode.None,

            // Optional performance tuning
            ConnectionTimeout = 15,
            DefaultCommandTimeout = 30
        };

        return builder.ConnectionString;
    }
}
>>>>>>> upgrade-to-NET8-1
