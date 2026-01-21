using My.Api.Application;
using My.Api.Infrastructure;
using My.Api.Presentation.Extensions;
using My.Api.Presentation.Middleware;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog with optional OpenTelemetry sink
builder.Host.UseSerilog((context, configuration) =>
{
    configuration
        .ReadFrom.Configuration(context.Configuration)
        .Enrich.FromLogContext()
        .Enrich.WithProperty("Application", "My.Api")
        .WriteTo.Console();

    var seqUrl = context.Configuration["Serilog:SeqUrl"];
    if (!string.IsNullOrEmpty(seqUrl))
    {
        configuration.WriteTo.Seq(seqUrl);
    }

    // Forward Serilog logs to OpenTelemetry when enabled
    var otelEndpoint = Environment.GetEnvironmentVariable("OTEL_EXPORTER_OTLP_ENDPOINT");
    if (!string.IsNullOrEmpty(otelEndpoint) && IsOtelLogsEnabled())
    {
        configuration.WriteTo.OpenTelemetry(options =>
        {
            options.Endpoint = otelEndpoint;
            options.ResourceAttributes = new Dictionary<string, object>
            {
                ["service.name"] = Environment.GetEnvironmentVariable("OTEL_SERVICE_NAME") ?? "My.Api"
            };
        });
    }
});

// Configure OpenTelemetry logging provider
builder.Host.UseOpenTelemetryLogging();

// Add services
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// Add OpenTelemetry tracing and metrics
builder.Services.AddTelemetry();

builder.Services.AddControllers();
builder.Services.AddSwaggerConfiguration();
builder.Services.AddHealthChecksConfiguration(builder.Configuration);

var app = builder.Build();

// Configure middleware pipeline
app.UseMiddleware<CorrelationIdMiddleware>();
app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseSerilogRequestLogging();

if (app.Environment.IsDevelopment())
{
    app.UseSwaggerConfiguration();
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();
app.MapHealthCheckEndpoints();

app.Run();

static bool IsOtelLogsEnabled()
{
    var value = Environment.GetEnvironmentVariable("OTEL_LOGS_ENABLED");
    return string.Equals(value, "true", StringComparison.OrdinalIgnoreCase) || value == "1";
}

// Make Program class accessible for integration tests
public partial class Program { }
