using FluentAssertions;
using ONE_Classics_Nexus.Domain.Entities;
using ClientEntity = ONE_Classics_Nexus.Domain.Entities.Clients;

namespace ONE_Classics_Nexus.Tests.Domain.Clients;

public sealed class ClientEntityTests
{
    [Fact]
    public void Client_Create_ValidData_InitializesSchemaRequiredFields()
    {
        var actorId = Guid.NewGuid();

        var client = ClientEntity.Create(
            clientNumber: "CN000001",
            clientTypeCode: ClientTypeCodes.Individual,
            email: "client@example.com",
            phone: "555-0100",
            createdByUserId: actorId,
            firstName: "Ada",
            lastName: "Lovelace");

        client.ClientId.Should().NotBeEmpty();
        client.ClientNumber.Should().Be("CN000001");
        client.ClientTypeCode.Should().Be(ClientTypeCodes.Individual);
        client.DisplayName.Should().Be("Ada Lovelace");
        client.Email.Should().Be("client@example.com");
        client.Phone.Should().Be("555-0100");
        client.RowVersion.Equals(1UL).Should().BeTrue();
        client.CreatedByUserId.Should().Be(actorId);
        client.UpdatedByUserId.Should().Be(actorId);
        client.CreatedAtUtc.Kind.Should().Be(DateTimeKind.Utc);
        client.UpdatedAtUtc.Should().Be(client.CreatedAtUtc);
        client.StatusCode.Should().Be(ClientStatusCodes.Active);
    }

    [Fact]
    public void Client_Create_OrganizationWithoutDisplayName_UsesOrganizationName()
    {
        var client = ClientEntity.Create(
            clientNumber: "CN000002",
            clientTypeCode: ClientTypeCodes.Organization,
            email: "office@example.com",
            phone: "555-0101",
            createdByUserId: Guid.NewGuid(),
            organizationName: "  Example Classics  ");

        client.DisplayName.Should().Be("Example Classics");
        client.OrganizationName.Should().Be("Example Classics");
    }

    [Fact]
    public void Client_Create_BlankOptionalFields_AreNull()
    {
        var client = ClientEntity.Create(
            clientNumber: "CN000003",
            clientTypeCode: ClientTypeCodes.Individual,
            email: "client@example.com",
            phone: "555-0102",
            createdByUserId: Guid.NewGuid(),
            firstName: "Ada",
            lastName: "Lovelace",
            addressLine1: " ",
            preferredContactMethod: " ",
            notes: " ");

        client.AddressLine1.Should().BeNull();
        client.PreferredContactMethod.Should().BeNull();
        client.Notes.Should().BeNull();
    }
}
