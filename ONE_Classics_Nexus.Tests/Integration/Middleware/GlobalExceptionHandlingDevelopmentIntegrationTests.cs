using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Hosting; // Add this using directive
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using ONE_Classics_Nexus.Tests.Integration.Infrastructure;
using ONE_Classics_Nexus.Tests.Integration.Vehicles;
using Xunit;

namespace ONE_Classics_Nexus.Tests.Integration.Middleware;

public sealed class GlobalExceptionHandlingDevelopmentIntegrationTests
{
    private readonly TestDatabaseHelper _db;

    public GlobalExceptionHandlingDevelopmentIntegrationTests()
    {
        var configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile("appsettings.Test.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString =
            configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Missing ConnectionStrings:DefaultConnection for integration tests.");

        _db = new TestDatabaseHelper(connectionString);
    }

    [Fact(DisplayName = "MW-D-001 Development mode includes full exception detail for Conflict")]
    public async Task MW_D_001_DevelopmentMode_ConflictReturnsFullDetail()
    {
        // Build configuration to pass test DB connection string into test host
        var configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile("appsettings.Test.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString =
            configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Missing ConnectionStrings:DefaultConnection for integration tests.");

        // Arrange: create a factory that forces Environment = Development and injects test DB connection string
        using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Development");
            builder.ConfigureAppConfiguration((ctx, cb) =>
            {
                // Ensure the app uses the same test DB connection string as the integration tests
                cb.AddInMemoryCollection(new[]
                {
                    new KeyValuePair<string, string>("ConnectionStrings:DefaultConnection", connectionString)
                });
            });
        });

        var client = factory.CreateClient();

        var request = VehicleTestData.CreateValidRequest();

        try
        {
            // Ensure initial create succeeds
            var created = await client.PostAsJsonAsync("/api/vehicles", request);
            created.StatusCode.Should().BeOneOf(HttpStatusCode.Created, HttpStatusCode.OK);

            // Act: attempt duplicate create
            var duplicate = await client.PostAsJsonAsync("/api/vehicles", request);

            // Assert: middleware translated to 409 Conflict
            duplicate.StatusCode.Should().Be(HttpStatusCode.Conflict);

            var body = await duplicate.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(body);
            var root = doc.RootElement;

            // traceId and correlationId present
            root.TryGetProperty("traceId", out var traceEl).Should().BeTrue();
            traceEl.GetString().Should().NotBeNullOrWhiteSpace();

            root.TryGetProperty("correlationId", out var corrEl).Should().BeTrue();
            corrEl.GetString().Should().NotBeNullOrWhiteSpace();

            // In Development the 'detail' should contain exception type, message and stack trace
            root.TryGetProperty("detail", out var detailEl).Should().BeTrue();
            var detail = detailEl.GetString() ?? string.Empty;
            detail.Should().Contain("ConflictException");
            detail.Should().Contain(request.Vin);
            detail.Should().Contain(" at ");
        }
        finally
        {
            if (!string.IsNullOrEmpty(request.Vin))
            {
                await _db.DeleteVehicleByVinAsync(request.Vin);
            }
        }
    }
}