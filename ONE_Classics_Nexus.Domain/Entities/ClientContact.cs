using System;
namespace ONE_Classics_Nexus.Domain.Entities;

public sealed class ClientContact
{
    public Guid ClientContactId { get; set; }

    public Guid ClientId { get; set; }

    public string DisplayName { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string? Title { get; set; }

    public string? Department { get; set; }

    public string Email { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public string? AlternatePhone { get; set; }

    public string? PreferredContactMethod { get; set; }

    public bool IsPrimary { get; set; }

    public bool IsActive { get; set; } = true;

    public string? Notes { get; set; }

    public ulong RowVersion { get; set; } = 1;

    public DateTime CreatedAtUtc { get; set; }

    public Guid CreatedByUserId { get; set; }

    public DateTime UpdatedAtUtc { get; set; }

    public Guid UpdatedByUserId { get; set; }

    public static ClientContact Create(
        Guid clientId,
        string firstName,
        string lastName,
        string email,
        string phone,
        Guid createdByUserId,
        string? displayName = null,
        string? title = null,
        string? department = null,
        string? alternatePhone = null,
        string? preferredContactMethod = null,
        string? notes = null,
        bool isPrimary = false)
    {
        if (clientId == Guid.Empty)
        {
            throw new ArgumentException(
                "ClientId is required.",
                nameof(clientId));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        ArgumentException.ThrowIfNullOrWhiteSpace(phone);
        if (createdByUserId == Guid.Empty)
        {
            throw new ArgumentException("An acting user is required.", nameof(createdByUserId));
        }

        var now = DateTime.UtcNow;

        var contact = new ClientContact
        {
            ClientContactId = Guid.NewGuid(),
            ClientId = clientId,
            Title = Normalize(title),
            Department = Normalize(department),
            Email = email.Trim(),
            Phone = phone.Trim(),
            AlternatePhone = Normalize(alternatePhone),
            PreferredContactMethod = Normalize(preferredContactMethod),
            Notes = Normalize(notes),
            IsPrimary = isPrimary,
            CreatedAtUtc = now,
            CreatedByUserId = createdByUserId,
            UpdatedAtUtc = now,
            UpdatedByUserId = createdByUserId
        };
        contact.SetName(firstName, lastName, displayName);
        return contact;
    }

    public void SetName(string firstName, string lastName, string? displayName = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(firstName);
        ArgumentException.ThrowIfNullOrWhiteSpace(lastName);
        var name = Normalize(displayName) ?? $"{firstName.Trim()} {lastName.Trim()}";
        if (name.Length > 200)
        {
            throw new ArgumentException("DisplayName must not exceed 200 characters. Supply a shorter display name.", nameof(displayName));
        }

        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        DisplayName = name;
    }

    public void Touch(Guid updatedByUserId)
    {
        if (updatedByUserId == Guid.Empty)
        {
            throw new ArgumentException("An acting user is required.", nameof(updatedByUserId));
        }

        UpdatedAtUtc = DateTime.UtcNow;
        UpdatedByUserId = updatedByUserId;
    }

    public void SetPrimary(bool isPrimary, Guid updatedByUserId)
    {
        Touch(updatedByUserId);
        IsPrimary = isPrimary;
    }

    private static string? Normalize(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
