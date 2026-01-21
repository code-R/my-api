using My.Api.Application.Common.Interfaces;

namespace My.Api.Infrastructure.Services;

/// <summary>
/// Default implementation of IDateTimeProvider using system time.
/// </summary>
public class DateTimeProvider : IDateTimeProvider
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
    public DateTimeOffset Now => DateTimeOffset.Now;
}
