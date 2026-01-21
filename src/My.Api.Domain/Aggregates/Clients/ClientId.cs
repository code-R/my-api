using My.Api.Domain.Common.ValueObjects;

namespace My.Api.Domain.Aggregates.Clients;

/// <summary>
/// Strongly-typed identifier for Client entities.
/// </summary>
public record ClientId(int Value) : EntityId<ClientId>(Value)
{
    public static ClientId Create(int value) => new(value);
}
