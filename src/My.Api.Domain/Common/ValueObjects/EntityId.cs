namespace My.Api.Domain.Common.ValueObjects;

/// <summary>
/// A strongly-typed entity identifier to prevent primitive obsession.
/// </summary>
public abstract record EntityId<T>(int Value) where T : EntityId<T>
{
    public override string ToString() => Value.ToString();

    public static implicit operator int(EntityId<T> id) => id.Value;
}
