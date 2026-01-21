using System.Diagnostics;
using My.Api.Application.Common.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace My.Api.Application.Common.Behaviors;

/// <summary>
/// MediatR pipeline behavior that logs warnings for slow requests.
/// </summary>
public class PerformanceBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private const int SlowRequestThresholdMs = 500;

    private readonly ILogger<PerformanceBehavior<TRequest, TResponse>> _logger;
    private readonly ICurrentUserService _currentUserService;

    public PerformanceBehavior(
        ILogger<PerformanceBehavior<TRequest, TResponse>> logger,
        ICurrentUserService currentUserService)
    {
        _logger = logger;
        _currentUserService = currentUserService;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();

        var response = await next();

        stopwatch.Stop();

        var elapsedMs = stopwatch.ElapsedMilliseconds;

        if (elapsedMs > SlowRequestThresholdMs)
        {
            var requestName = typeof(TRequest).Name;
            var userId = _currentUserService.UserId ?? "anonymous";
            var userName = _currentUserService.UserName ?? "anonymous";

            _logger.LogWarning(
                "Slow request: {RequestName} ({ElapsedMilliseconds}ms) by {UserId} ({UserName})",
                requestName,
                elapsedMs,
                userId,
                userName);
        }

        return response;
    }
}
