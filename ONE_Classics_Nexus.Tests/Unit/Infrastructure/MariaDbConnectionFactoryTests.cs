using FluentAssertions;
using Microsoft.Extensions.Configuration;
using ONE_Classics_Nexus.Infrastructure.Database;

namespace ONE_Classics_Nexus.Tests.Unit.Infrastructure;

public sealed class MariaDbConnectionFactoryTests
{
    [Fact]
    public void Create_WhenMariaDbIsConfigured_UsesMariaDbConnection()
    {
        var configuration = CreateConfiguration(
            "Server=localhost;Port=3306;Database=mariadb_configured",
            "Server=localhost;Port=3306;Database=default_configured");

        using var connection = new MariaDbConnectionFactory(configuration).Create();

        connection.Database.Should().Be("mariadb_configured");
        connection.DataSource.Should().Be("localhost");
    }

    [Theory]
    [InlineData(null)]
    [InlineData(" ")]
    public void Create_WhenMariaDbIsMissing_UsesDefaultConnection(string? mariaDb)
    {
        var configuration = CreateConfiguration(
            mariaDb,
            "Server=localhost;Port=3306;Database=one_classics_nexus_test");

        using var connection = new MariaDbConnectionFactory(configuration).Create();

        connection.Database.Should().Be("one_classics_nexus_test");
        connection.DataSource.Should().Be("localhost");
    }

    [Fact]
    public void Constructor_WhenConnectionsAreMissing_Throws()
    {
        var configuration = CreateConfiguration(null, null);

        var create = () => new MariaDbConnectionFactory(configuration);

        create.Should().Throw<InvalidOperationException>()
            .WithMessage("Connection string 'MariaDb' or 'DefaultConnection' was not found.");
    }

    private static IConfiguration CreateConfiguration(string? mariaDb, string? defaultConnection)
    {
        return new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:MariaDb"] = mariaDb,
                ["ConnectionStrings:DefaultConnection"] = defaultConnection
            })
            .Build();
    }
}
