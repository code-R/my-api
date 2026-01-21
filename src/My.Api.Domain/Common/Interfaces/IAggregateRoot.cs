namespace My.Api.Domain.Common.Interfaces;

/// <summary>
/// Marker interface for aggregate roots in DDD.
/// Aggregate roots are the only entities that can be accessed directly from repositories.
/// </summary>
public interface IAggregateRoot : IEntity
{
}
