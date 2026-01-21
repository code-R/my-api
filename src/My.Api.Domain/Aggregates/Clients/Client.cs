using My.Api.Domain.Common.Interfaces;

namespace My.Api.Domain.Aggregates.Clients;

/// <summary>
/// Represents a client (tenant) in the system.
/// This is an aggregate root that owns related entities.
/// </summary>
public class Client : IAggregateRoot, IEntity<int>, IAuditable, ISoftDeletable
{
    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public string ClientIdentifier { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }

    // IAuditable
    public DateTimeOffset CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTimeOffset? ModifiedAt { get; set; }
    public string? ModifiedBy { get; set; }

    // ISoftDeletable
    public bool IsDeleted { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }
    public string? DeletedBy { get; set; }

    private Client() { } // For EF Core

    public static Client Create(string name, string clientIdentifier, string? description = null)
    {
        return new Client
        {
            Name = name,
            ClientIdentifier = clientIdentifier,
            Description = description,
            IsActive = true
        };
    }

    public void UpdateName(string name)
    {
        Name = name;
    }

    public void UpdateDescription(string? description)
    {
        Description = description;
    }

    public void Activate()
    {
        IsActive = true;
    }

    public void Deactivate()
    {
        IsActive = false;
    }
}
