using FluentAssertions;
using ONE_Classics_Nexus.Domain.Entities;

namespace ONE_Classics_Nexus.Tests.Domain.Clients;

public sealed class ClientContactTests
{
    [Fact]
    public void Create_InitializesLiveSchemaFieldsAndAuditActors()
    {
        var clientId = Guid.NewGuid();
        var actorId = Guid.NewGuid();
        var contact = ClientContact.Create(clientId, "  Mary Ann  ", "  van der Berg  ",
            "  contact@example.com  ", "  555-0100  ", actorId, title: "  Owner  ", isPrimary: true);

        contact.ClientContactId.Should().NotBeEmpty();
        contact.ClientId.Should().Be(clientId);
        contact.FirstName.Should().Be("Mary Ann");
        contact.LastName.Should().Be("van der Berg");
        contact.DisplayName.Should().Be("Mary Ann van der Berg");
        contact.Title.Should().Be("Owner");
        contact.Email.Should().Be("contact@example.com");
        contact.Phone.Should().Be("555-0100");
        contact.IsPrimary.Should().BeTrue();
        contact.IsActive.Should().BeTrue();
        contact.RowVersion.Should().Be(1UL);
        contact.CreatedByUserId.Should().Be(actorId);
        contact.UpdatedByUserId.Should().Be(actorId);
        contact.CreatedAtUtc.Kind.Should().Be(DateTimeKind.Utc);
        contact.UpdatedAtUtc.Should().Be(contact.CreatedAtUtc);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Create_RequiresFirstName(string? name)
    {
        var create = () => ClientContact.Create(Guid.NewGuid(), name!, "Lovelace", "ada@example.com", "555-0100", Guid.NewGuid());

        create.Should().Throw<ArgumentException>().WithParameterName("firstName");
    }

    [Fact]
    public void Create_RequiresClientId()
    {
        var create = () => ClientContact.Create(Guid.Empty, "Ada", "Lovelace", "ada@example.com", "555-0100", Guid.NewGuid());

        create.Should().Throw<ArgumentException>().WithParameterName("clientId");
    }

    [Fact]
    public void Create_RequiresAuditActor()
    {
        var create = () => ClientContact.Create(Guid.NewGuid(), "Ada", "Lovelace", "ada@example.com", "555-0100", Guid.Empty);

        create.Should().Throw<ArgumentException>().WithParameterName("createdByUserId");
    }

    [Fact]
    public void Create_NormalizesOptionalFieldsAndPreservesExplicitDisplayName()
    {
        var contact = ClientContact.Create(Guid.NewGuid(), "Ada", "Lovelace", "ada@example.com", "555-0100", Guid.NewGuid(),
            displayName: "  Countess of Lovelace  ", title: " ", department: " ", alternatePhone: " ", notes: " ");

        contact.DisplayName.Should().Be("Countess of Lovelace");
        contact.Title.Should().BeNull();
        contact.Department.Should().BeNull();
        contact.AlternatePhone.Should().BeNull();
        contact.Notes.Should().BeNull();
        contact.IsPrimary.Should().BeFalse();
    }

    [Theory]
    [InlineData(99, 100)]
    [InlineData(100, 99)]
    public void Create_AcceptsDerivedDisplayNameAtColumnLimit(int firstLength, int lastLength)
    {
        var contact = ClientContact.Create(Guid.NewGuid(), new string('a', firstLength), new string('b', lastLength),
            "ada@example.com", "555-0100", Guid.NewGuid());

        contact.DisplayName.Should().HaveLength(200);
    }

    [Fact]
    public void SetName_RejectsOverlongDerivedNameWithoutChangingExistingNames()
    {
        var contact = ClientContact.Create(Guid.NewGuid(), "Ada", "Lovelace", "ada@example.com", "555-0100", Guid.NewGuid());

        var rename = () => contact.SetName(new string('a', 100), new string('b', 100));

        rename.Should().Throw<ArgumentException>().WithParameterName("displayName");
        contact.FirstName.Should().Be("Ada");
        contact.LastName.Should().Be("Lovelace");
        contact.DisplayName.Should().Be("Ada Lovelace");
        contact.SetName(new string('a', 100), new string('b', 100), new string('c', 200));
        contact.DisplayName.Should().HaveLength(200);
    }

    [Fact]
    public void SetPrimary_UpdatesTimestampWithoutChangingIdentityOrCreationDate()
    {
        var contact = ClientContact.Create(Guid.NewGuid(), "Ada", "Lovelace", "ada@example.com", "555-0100", Guid.NewGuid());
        var id = contact.ClientContactId;
        var actorId = Guid.NewGuid();
        var createdAt = contact.CreatedAtUtc;
        var createdBy = contact.CreatedByUserId;
        contact.UpdatedAtUtc = DateTime.UnixEpoch;

        contact.SetPrimary(true, actorId);

        contact.IsPrimary.Should().BeTrue();
        contact.ClientContactId.Should().Be(id);
        contact.CreatedAtUtc.Should().Be(createdAt);
        contact.CreatedByUserId.Should().Be(createdBy);
        contact.UpdatedByUserId.Should().Be(actorId);
        contact.RowVersion.Should().Be(1UL);
        contact.UpdatedAtUtc.Should().BeOnOrAfter(createdAt);
    }
}
