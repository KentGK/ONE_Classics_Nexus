using FluentAssertions;
using ONE_Classics_Nexus.API.Contracts.Clients;
using ONE_Classics_Nexus.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace ONE_Classics_Nexus.Tests.Unit.Clients;

public sealed class ClientStatusContractTests
{
    [Theory]
    [InlineData("Active")]
    [InlineData("Inactive")]
    [InlineData("Merged")]
    public void ClientWriteContracts_AcceptSupportedStatuses(string statusCode)
    {
        Validate(CreateRequest(statusCode)).Should().BeEmpty();
        Validate(UpdateRequest(statusCode)).Should().BeEmpty();
    }

    [Theory]
    [InlineData("Archived")]
    [InlineData("Unknown")]
    public void ClientWriteContracts_RejectUnsupportedStatuses(string statusCode)
    {
        Validate(CreateRequest(statusCode))
            .Should().Contain(result => result.MemberNames.Contains(nameof(CreateClientRequest.StatusCode)));
        Validate(UpdateRequest(statusCode))
            .Should().Contain(result => result.MemberNames.Contains(nameof(UpdateClientRequest.StatusCode)));
    }

    [Fact]
    public void ClientStatusCodes_NormalizeCaseAndRejectUnknownValues()
    {
        ClientStatusCodes.Normalize("merged").Should().Be(ClientStatusCodes.Merged);
        ClientStatusCodes.IsValid("Archived").Should().BeFalse();
        Action normalizeUnknown = () => ClientStatusCodes.Normalize("Archived");
        normalizeUnknown.Should().Throw<ArgumentException>();
    }

    private static IReadOnlyList<ValidationResult> Validate(object request)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(request, new ValidationContext(request), results, validateAllProperties: true);
        return results;
    }

    private static CreateClientRequest CreateRequest(string statusCode) => new(
        ClientTypeCode: ClientTypeCodes.Individual,
        FirstName: "Ada",
        LastName: "Lovelace",
        MiddleName: null,
        DisplayName: "Ada Lovelace",
        Email: "ada@example.com",
        Phone: "555-0100",
        OrganizationName: null,
        OrganizationType: null,
        StatusCode: statusCode,
        AddressLine1: null,
        AddressLine2: null,
        City: null,
        StateRegion: null,
        PostalCode: null,
        PreferredContactMethod: null,
        Notes: null);

    private static UpdateClientRequest UpdateRequest(string statusCode) => new(
        ClientTypeCode: ClientTypeCodes.Individual,
        FirstName: "Ada",
        LastName: "Lovelace",
        MiddleName: null,
        DisplayName: "Ada Lovelace",
        Email: "ada@example.com",
        Phone: "555-0100",
        OrganizationName: null,
        OrganizationType: null,
        StatusCode: statusCode,
        AddressLine1: null,
        AddressLine2: null,
        City: null,
        StateRegion: null,
        PostalCode: null,
        PreferredContactMethod: null,
        Notes: null);
}
