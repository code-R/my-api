namespace My.Api.Application.Common.Interfaces;

/// <summary>
/// Abstraction over date/time operations for testability.
/// </summary>
public interface IDateTimeProvider
{
    DateTimeOffset UtcNow { get; }
    DateTimeOffset Now { get; }
}
