using System.ComponentModel.DataAnnotations;

namespace ONE_Classics_Nexus.API.Contracts.Clients;

public sealed record CreateClientRequest(
    [Required, StringLength(30)] string ClientTypeCode,
    [StringLength(100)] string? FirstName,
    [StringLength(100)] string? LastName,
    [StringLength(100)] string? MiddleName,
    [StringLength(200)] string? DisplayName,
    [Required, StringLength(254), EmailAddress] string Email,
    [Required, StringLength(40)] string Phone,
    [StringLength(200)] string? OrganizationName,
    [StringLength(100)] string? OrganizationType,
    [property: Required, StringLength(20), RegularExpression("^(Active|Inactive|Merged)$", ErrorMessage = "StatusCode must be Active, Inactive, or Merged.")] string StatusCode,
    [StringLength(200)] string? AddressLine1,
    [StringLength(200)] string? AddressLine2,
    [StringLength(100)] string? City,
    [StringLength(100)] string? StateRegion,
    [StringLength(30)] string? PostalCode,
    [StringLength(20)] string? PreferredContactMethod,
    string? Notes);

public sealed record UpdateClientRequest(
    [Required, StringLength(30)] string ClientTypeCode,
    [StringLength(100)] string? FirstName,
    [StringLength(100)] string? LastName,
    [StringLength(100)] string? MiddleName,
    [Required, StringLength(200)] string DisplayName,
    [Required, StringLength(254), EmailAddress] string Email,
    [Required, StringLength(40)] string Phone,
    [StringLength(200)] string? OrganizationName,
    [StringLength(100)] string? OrganizationType,
    [property: Required, StringLength(20), RegularExpression("^(Active|Inactive|Merged)$", ErrorMessage = "StatusCode must be Active, Inactive, or Merged.")] string StatusCode,
    [StringLength(200)] string? AddressLine1,
    [StringLength(200)] string? AddressLine2,
    [StringLength(100)] string? City,
    [StringLength(100)] string? StateRegion,
    [StringLength(30)] string? PostalCode,
    [StringLength(20)] string? PreferredContactMethod,
    string? Notes);

public sealed record ClientResponse(
    Guid ClientId,
    string ClientNumber,
    string ClientTypeCode,
    string? FirstName,
    string? LastName,
    string? MiddleName,
    string DisplayName,
    string Email,
    string Phone,
    string? OrganizationName,
    string? OrganizationType,
    string StatusCode,
    string? AddressLine1,
    string? AddressLine2,
    string? City,
    string? StateRegion,
    string? PostalCode,
    string? PreferredContactMethod,
    string? Notes,
    ulong RowVersion,
    DateTime CreatedAtUtc,
    Guid CreatedByUserId,
    DateTime UpdatedAtUtc,
    Guid UpdatedByUserId);

public sealed record CreateClientContactRequest(
    [Required, StringLength(100)] string FirstName,
    [Required, StringLength(100)] string LastName,
    [Required, StringLength(254), EmailAddress] string Email,
    [Required, StringLength(40)] string Phone,
    [StringLength(200)] string? DisplayName = null,
    [StringLength(120)] string? Title = null,
    [StringLength(100)] string? Department = null,
    [StringLength(40)] string? AlternatePhone = null,
    [RegularExpression("^(EMAIL|PHONE|SMS|MAIL|OTHER)$")] string? PreferredContactMethod = null,
    string? Notes = null,
    bool IsPrimary = false);

public sealed record UpdateClientContactRequest(
    [Required, StringLength(100)] string FirstName,
    [Required, StringLength(100)] string LastName,
    [Required, StringLength(254), EmailAddress] string Email,
    [Required, StringLength(40)] string Phone,
    ulong RowVersion,
    [StringLength(200)] string? DisplayName = null,
    [StringLength(120)] string? Title = null,
    [StringLength(100)] string? Department = null,
    [StringLength(40)] string? AlternatePhone = null,
    [RegularExpression("^(EMAIL|PHONE|SMS|MAIL|OTHER)$")] string? PreferredContactMethod = null,
    string? Notes = null,
    bool IsPrimary = false,
    bool IsActive = true);

public sealed record ClientContactResponse(
    Guid ClientContactId,
    Guid ClientId,
    string DisplayName,
    string FirstName,
    string LastName,
    string? Title,
    string? Department,
    string Email,
    string Phone,
    string? AlternatePhone,
    string? PreferredContactMethod,
    bool IsPrimary,
    bool IsActive,
    string? Notes,
    ulong RowVersion,
    DateTime CreatedAtUtc,
    Guid CreatedByUserId,
    DateTime UpdatedAtUtc,
    Guid UpdatedByUserId);

public static class ClientResponseMapper
{
    public static ClientResponse MapClientResponse(
        ONE_Classics_Nexus.Domain.Entities.Clients client)
    {
        return new ClientResponse(
            client.ClientId,
            client.ClientNumber,
            client.ClientTypeCode,
            client.FirstName,
            client.LastName,
            client.MiddleName,
            client.DisplayName,
            client.Email,
            client.Phone,
            client.OrganizationName,
            client.OrganizationType,
            client.StatusCode,
            client.AddressLine1,
            client.AddressLine2,
            client.City,
            client.StateRegion,
            client.PostalCode,
            client.PreferredContactMethod,
            client.Notes,
            client.RowVersion,
            client.CreatedAtUtc,
            client.CreatedByUserId,
            client.UpdatedAtUtc,
            client.UpdatedByUserId);
    }
}
