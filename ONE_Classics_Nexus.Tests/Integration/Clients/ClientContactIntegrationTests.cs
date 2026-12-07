using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Dapper;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.AspNetCore.Mvc.Testing;
using MySqlConnector;
using ONE_Classics_Nexus.API.Contracts.Clients;
using ONE_Classics_Nexus.Application.AppraisalRequests;
using ONE_Classics_Nexus.Domain.Entities;
using ONE_Classics_Nexus.Tests.Integration.Infrastructure;

namespace ONE_Classics_Nexus.Tests.Integration.Clients;

public sealed class ClientContactIntegrationTests : IClassFixture<NexusApiFactory>, IDisposable
{
    private const string ContactColumns = """
        client_contact_id AS ClientContactId, client_id AS ClientId,
        display_name AS DisplayName, first_name AS FirstName, last_name AS LastName,
        title AS Title, department AS Department, email AS Email, phone AS Phone,
        alternate_phone AS AlternatePhone, preferred_contact_method AS PreferredContactMethod,
        is_primary AS IsPrimary, is_active AS IsActive, notes AS Notes, row_version AS RowVersion,
        created_at_utc AS CreatedAtUtc, created_by_user_id AS CreatedByUserId,
        updated_at_utc AS UpdatedAtUtc, updated_by_user_id AS UpdatedByUserId
        """;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private readonly HttpClient _anonymousClient;
    private readonly string _connectionString;

    public ClientContactIntegrationTests(NexusApiFactory factory)
    {
        _anonymousClient = factory.CreateClient();
        _factory = factory.WithWebHostBuilder(builder => builder.ConfigureServices(services =>
        {
            services.RemoveAll<ICurrentNexusUser>();
            services.AddSingleton<ICurrentNexusUser>(new TestCurrentUser());
        }));
        _client = _factory.CreateClient();
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile("appsettings.Test.json")
            .AddEnvironmentVariables()
            .Build();
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Missing integration-test database connection.");
    }

    [Fact]
    public async Task GetContacts_ReportedClient_ReturnsStoredFields()
    {
        var clientId = Guid.Parse("10000000-0000-0000-0000-000000000001");
        await using var connection = new MySqlConnection(_connectionString);
        var expected = (await connection.QueryAsync<ClientContact>(
            $"SELECT {ContactColumns} FROM client_contacts WHERE client_id = @ClientId ORDER BY is_primary DESC, created_at_utc;",
            new { ClientId = clientId.ToString() })).ToArray();

        var response = await _client.GetAsync($"/api/clients/{clientId}/contacts", TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.OK, await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        var contacts = await response.Content.ReadFromJsonAsync<ClientContactResponse[]>(cancellationToken: TestContext.Current.CancellationToken);
        contacts.Should().BeEquivalentTo(expected, options => options.WithStrictOrdering());
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        foreach (var contact in json.RootElement.EnumerateArray())
        {
            contact.EnumerateObject().Select(property => property.Name).Should().BeEquivalentTo(
                "clientContactId", "clientId", "displayName", "firstName", "lastName", "title", "department",
                "email", "phone", "alternatePhone", "preferredContactMethod", "isPrimary", "isActive", "notes",
                "rowVersion", "createdAtUtc", "createdByUserId", "updatedAtUtc", "updatedByUserId");
        }
    }

    [Fact]
    public async Task GetContacts_UnknownClient_ReturnsEmptyArray()
    {
        var response = await _client.GetAsync($"/api/clients/{Guid.NewGuid()}/contacts", TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        (await response.Content.ReadFromJsonAsync<ClientContactResponse[]>(cancellationToken: TestContext.Current.CancellationToken)).Should().BeEmpty();
    }

    [Fact]
    public async Task ContactCrud_PersistsCanonicalFields_AndPreservesOwnershipAndCreationTime()
    {
        await using var connection = new MySqlConnection(_connectionString);
        var clientId = await connection.QuerySingleAsync<Guid>(
            "SELECT client_id FROM clients ORDER BY client_id LIMIT 1;");
        var marker = $"Contact regression {Guid.NewGuid():N}";
        var request = new CreateClientContactRequest("Mary Ann", "van der Berg", "contact@example.com", "555-0100",
            DisplayName: marker, Title: "Owner", Department: "Operations", AlternatePhone: "555-0101",
            PreferredContactMethod: "EMAIL", Notes: "Regression test");
        Guid? contactId = null;

        try
        {
            var response = await _client.PostAsJsonAsync($"/api/clients/{clientId}/contacts", request, cancellationToken: TestContext.Current.CancellationToken);
            response.StatusCode.Should().Be(HttpStatusCode.Created, await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
            var created = await response.Content.ReadFromJsonAsync<ClientContactResponse>(cancellationToken: TestContext.Current.CancellationToken);
            created.Should().NotBeNull();
            contactId = created!.ClientContactId;
            contactId.Should().NotBe(Guid.Empty);
            created.ClientId.Should().Be(clientId);
            created.DisplayName.Should().Be(marker);
            created.FirstName.Should().Be("Mary Ann");
            created.LastName.Should().Be("van der Berg");
            created.Title.Should().Be("Owner");
            created.Department.Should().Be("Operations");
            created.AlternatePhone.Should().Be("555-0101");
            created.PreferredContactMethod.Should().Be("EMAIL");
            created.Notes.Should().Be("Regression test");
            created.IsActive.Should().BeTrue();
            created.RowVersion.Should().Be(1UL);
            created.CreatedByUserId.Should().Be(TestAuthHandler.UserId);
            created.UpdatedByUserId.Should().Be(TestAuthHandler.UserId);
            created.CreatedAtUtc.Should().NotBe(default);
            created.UpdatedAtUtc.Should().Be(created.CreatedAtUtc);

            var get = await _client.GetAsync(response.Headers.Location, TestContext.Current.CancellationToken);
            get.StatusCode.Should().Be(HttpStatusCode.OK);
            var read = await get.Content.ReadFromJsonAsync<ClientContactResponse>(cancellationToken: TestContext.Current.CancellationToken);
            read.Should().BeEquivalentTo(created, options => options
                .Using<DateTime>(context => context.Subject.Should().BeCloseTo(context.Expectation, TimeSpan.FromMilliseconds(1)))
                .WhenTypeIs<DateTime>());

            var update = new UpdateClientContactRequest("Mary Ann", "van der Berg", "updated@example.com", "555-0199",
                created.RowVersion, DisplayName: marker, IsActive: false);
            var put = await _client.PutAsJsonAsync($"/api/clients/contacts/{contactId}", update, cancellationToken: TestContext.Current.CancellationToken);
            put.StatusCode.Should().Be(HttpStatusCode.OK, await put.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
            var updated = await put.Content.ReadFromJsonAsync<ClientContactResponse>(cancellationToken: TestContext.Current.CancellationToken);
            updated.Should().NotBeNull();
            updated!.Title.Should().BeNull();
            updated.Email.Should().Be("updated@example.com");
            updated.Phone.Should().Be("555-0199");
            updated.IsActive.Should().BeFalse();
            updated.RowVersion.Should().Be(2UL);
            updated.ClientId.Should().Be(clientId);
            updated.CreatedByUserId.Should().Be(created.CreatedByUserId);
            updated.UpdatedByUserId.Should().Be(TestAuthHandler.UserId);
            updated.CreatedAtUtc.Should().Be(read!.CreatedAtUtc);
            updated.UpdatedAtUtc.Should().BeOnOrAfter(read.UpdatedAtUtc);

            var stored = await connection.QuerySingleAsync<ClientContact>(
                $"SELECT {ContactColumns} FROM client_contacts WHERE client_contact_id = @Id;",
                new { Id = contactId.ToString() });
            stored.Should().BeEquivalentTo(updated);

            var stale = await _client.PutAsJsonAsync($"/api/clients/contacts/{contactId}", update, cancellationToken: TestContext.Current.CancellationToken);
            stale.StatusCode.Should().Be(HttpStatusCode.Conflict);
            var invalidPrimary = await _client.PutAsJsonAsync($"/api/clients/contacts/{contactId}", update with { RowVersion = updated.RowVersion, IsPrimary = true, IsActive = false }, cancellationToken: TestContext.Current.CancellationToken);
            invalidPrimary.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            var overlongName = await _client.PutAsJsonAsync($"/api/clients/contacts/{contactId}", update with { RowVersion = updated.RowVersion, FirstName = new string('a', 100), LastName = new string('b', 100), DisplayName = null }, cancellationToken: TestContext.Current.CancellationToken);
            overlongName.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var delete = await _client.DeleteAsync($"/api/clients/contacts/{contactId}", TestContext.Current.CancellationToken);
            delete.StatusCode.Should().Be(HttpStatusCode.NoContent);
            var missing = await _client.GetAsync($"/api/clients/contacts/{contactId}", TestContext.Current.CancellationToken);
            missing.StatusCode.Should().Be(HttpStatusCode.NotFound);
            var missingUpdate = await _client.PutAsJsonAsync($"/api/clients/contacts/{contactId}", update, cancellationToken: TestContext.Current.CancellationToken);
            missingUpdate.StatusCode.Should().Be(HttpStatusCode.NotFound);
            (await connection.ExecuteScalarAsync<int>(
                "SELECT COUNT(*) FROM client_contacts WHERE client_contact_id = @Id;",
                new { Id = contactId.ToString() })).Should().Be(0);
        }
        finally
        {
            await connection.ExecuteAsync("""
                DELETE FROM client_contacts
                WHERE client_id = @ClientId AND display_name = @Marker;
                """, new { ClientId = clientId.ToString(), Marker = marker });
        }
    }

    [Theory]
    [InlineData("firstName", "")]
    [InlineData("firstName", " ")]
    [InlineData("firstName", null)]
    [InlineData("lastName", "")]
    [InlineData("firstName", 101)]
    [InlineData("lastName", 101)]
    [InlineData("displayName", 201)]
    [InlineData("title", 121)]
    [InlineData("department", 101)]
    [InlineData("email", 255)]
    [InlineData("email", "")]
    [InlineData("phone", 41)]
    [InlineData("phone", null)]
    [InlineData("alternatePhone", 41)]
    [InlineData("preferredContactMethod", "INVALID")]
    public async Task ContactWrites_InvalidFields_ReturnBadRequest(string field, object? value)
    {
        var payload = new Dictionary<string, object?>
        {
            ["firstName"] = "Ada", ["lastName"] = "Lovelace",
            ["email"] = "ada@example.com", ["phone"] = "555-0100", ["rowVersion"] = 1UL
        };
        payload[field] = value is int length ? new string('x', length) : value;

        var post = await _client.PostAsJsonAsync($"/api/clients/{Guid.NewGuid()}/contacts", payload, cancellationToken: TestContext.Current.CancellationToken);
        var put = await _client.PutAsJsonAsync($"/api/clients/contacts/{Guid.NewGuid()}", payload, cancellationToken: TestContext.Current.CancellationToken);

        post.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        put.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateContact_WithoutActor_ReturnsUnauthorized()
    {
        var payload = new CreateClientContactRequest("Ada", "Lovelace", "ada@example.com", "555-0100");

        var response = await _anonymousClient.PostAsJsonAsync($"/api/clients/{Guid.NewGuid()}/contacts", payload, cancellationToken: TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    public void Dispose()
    {
        _client.Dispose();
        _anonymousClient.Dispose();
        _factory.Dispose();
    }

    private sealed class TestCurrentUser : ICurrentNexusUser
    {
        public Guid? UserId => TestAuthHandler.UserId;
    }
}
