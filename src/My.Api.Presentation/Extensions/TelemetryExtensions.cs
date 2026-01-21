using System.Reflection;
using OpenTelemetry;
using OpenTelemetry.Exporter;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace My.Api.Presentation.Extensions;

/// <summary>
/// Extension methods for configuring OpenTelemetry observability.
/// </summary>
public static class TelemetryExtensions
{
    private const string DefaultServiceName = "My.Api";

    /// <summary>
    /// Adds OpenTelemetry tracing, metrics, and logging based on environment configuration.
    /// </summary>
    public static IServiceCollection AddTelemetry(this IServiceCollection services)
    {
        var resourceBuilder = CreateResourceBuilder();

        // Tracing (when OTEL_TRACES_ENABLED=true)
        if (IsEnabled("OTEL_TRACES_ENABLED"))
        {
            services.AddOpenTelemetry()
                .WithTracing(tracing =>
                {
                    tracing
                        .SetResourceBuilder(resourceBuilder)
                        .AddAspNetCoreInstrumentation(options =>
                        {
                            options.RecordException = true;
                            options.Filter = ctx => !ctx.Request.Path.StartsWithSegments("/api/health");
                        })
                        .AddHttpClientInstrumentation(options => options.RecordException = true)
                        .AddEntityFrameworkCoreInstrumentation()
                        .AddOtlpExporter(ConfigureOtlpExporter);
                });
        }

        // Metrics (when OTEL_METRICS_ENABLED=true)
        if (IsEnabled("OTEL_METRICS_ENABLED"))
        {
            services.AddOpenTelemetry()
                .WithMetrics(metrics =>
                {
                    metrics
                        .SetResourceBuilder(resourceBuilder)
                        .AddAspNetCoreInstrumentation()
                        .AddHttpClientInstrumentation()
                        .AddOtlpExporter(ConfigureOtlpExporter);
                });
        }

        return services;
    }

    /// <summary>
    /// Configures OpenTelemetry logging provider.
    /// </summary>
    public static IHostBuilder UseOpenTelemetryLogging(this IHostBuilder hostBuilder)
    {
        if (!IsEnabled("OTEL_LOGS_ENABLED"))
            return hostBuilder;

        return hostBuilder.ConfigureLogging(logging =>
        {
            logging.AddOpenTelemetry(options =>
            {
                options.SetResourceBuilder(CreateResourceBuilder());
                options.IncludeScopes = true;
                options.IncludeFormattedMessage = true;
                options.ParseStateValues = true;
                options.AddOtlpExporter(ConfigureOtlpExporter);
            });
        });
    }

    private static ResourceBuilder CreateResourceBuilder()
    {
        var serviceName = Environment.GetEnvironmentVariable("OTEL_SERVICE_NAME") ?? DefaultServiceName;
        var serviceVersion = Environment.GetEnvironmentVariable("OTEL_SERVICE_VERSION") ?? GetServiceVersion();
        var serviceInstanceId = Environment.GetEnvironmentVariable("HOSTNAME") ?? Environment.MachineName;

        return ResourceBuilder.CreateDefault()
            .AddService(serviceName: serviceName, serviceVersion: serviceVersion, serviceInstanceId: serviceInstanceId)
            .AddAttributes(new Dictionary<string, object>
            {
                ["deployment.environment"] = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production",
                ["service.namespace"] = "My.Api"
            });
    }

    private static void ConfigureOtlpExporter(OtlpExporterOptions options)
    {
        var endpoint = Environment.GetEnvironmentVariable("OTEL_EXPORTER_OTLP_ENDPOINT") ?? "http://localhost:4317";
        options.Endpoint = new Uri(endpoint);

        var protocol = Environment.GetEnvironmentVariable("OTEL_EXPORTER_OTLP_PROTOCOL")?.ToLower();
        options.Protocol = protocol == "http/protobuf" ? OtlpExportProtocol.HttpProtobuf : OtlpExportProtocol.Grpc;
    }

    private static bool IsEnabled(string envVar)
    {
        var value = Environment.GetEnvironmentVariable(envVar);
        return string.Equals(value, "true", StringComparison.OrdinalIgnoreCase) || value == "1";
    }

    private static string GetServiceVersion()
    {
        return Assembly.GetEntryAssembly()
            ?.GetCustomAttribute<AssemblyInformationalVersionAttribute>()
            ?.InformationalVersion
            ?? Assembly.GetEntryAssembly()?.GetName().Version?.ToString()
            ?? "0.0.0";
    }
}
