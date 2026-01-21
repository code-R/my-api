namespace My.Api.Domain.Common.Interfaces;

/// <summary>
/// Marker interface for domain entities.
/// </summary>
public interface IEntity
{
}

/// <summary>
/// Generic entity interface with a typed identifier.
/// </summary>
public interface IEntity<TId> : IEntity where TId : notnull
{
    TId Id { get; }
}
