using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Testing;
using Microsoft.CodeAnalysis.Testing;
using My.Api.Analyzers.Analyzers.Logging;
using Xunit;

namespace My.Api.Analyzers.Tests;

public class NoStringInterpolationInLoggingAnalyzerTests
{
    [Fact]
    public async Task ReportsError_WhenStringInterpolationUsedInLogInformation()
    {
        var code = """
            public interface ILogger
            {
                void LogInformation(string message);
            }

            public class TestClass
            {
                private readonly ILogger _logger = null!;

                public void DoWork(string id)
                {
                    _logger.LogInformation($"Processing {id}");
                }
            }
            """;

        var test = new CSharpAnalyzerTest<NoStringInterpolationInLoggingAnalyzer, DefaultVerifier>
        {
            TestCode = code
        };

        test.ExpectedDiagnostics.Add(
            new DiagnosticResult(DiagnosticIds.NoStringInterpolationInLogging, DiagnosticSeverity.Error)
                .WithSpan(12, 32, 12, 50)
                .WithArguments("id", "Id"));

        await test.RunAsync();
    }

    [Fact]
    public async Task DoesNotReport_WhenStructuredLoggingUsed()
    {
        var code = """
            public interface ILogger
            {
                void LogInformation(string message, params object[] args);
            }

            public class TestClass
            {
                private readonly ILogger _logger = null!;

                public void DoWork(string id)
                {
                    _logger.LogInformation("Processing {Id}", id);
                }
            }
            """;

        var test = new CSharpAnalyzerTest<NoStringInterpolationInLoggingAnalyzer, DefaultVerifier>
        {
            TestCode = code
        };

        // Should not report any diagnostics since structured logging is used correctly
        await test.RunAsync();
    }
}
