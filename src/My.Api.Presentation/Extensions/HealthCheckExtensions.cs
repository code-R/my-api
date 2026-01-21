using HealthChecks.SqlServer;

namespace My.Api.Presentation.Extensions;

/// <summary>
/// Extension methods for configuring health checks.
/// </summary>
public static class HealthCheckExtensions
{
    public static IServiceCollection AddHealthChecksConfiguration(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddHealthChecks()
            .AddSqlServer(
                connectionString: connectionString!,
                name: "database",
                tags: ["ready"]);

        return services;
    }

    public static IEndpointRouteBuilder MapHealthCheckEndpoints(this IEndpointRouteBuilder endpoints)
    {
        // Liveness probe - always returns 200 if app is running
        endpoints.MapHealthChecks("/api/health/live", new()
        {
            Predicate = _ => false
        });

        // Readiness probe - checks if dependencies are ready
        endpoints.MapHealthChecks("/api/health/ready", new()
        {
            Predicate = check => check.Tags.Contains("ready")
        });

        // Full health check
        endpoints.MapHealthChecks("/api/health");

        return endpoints;
    }
}
