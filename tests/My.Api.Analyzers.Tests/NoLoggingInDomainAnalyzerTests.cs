using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Testing;
using Microsoft.CodeAnalysis.Testing;
using My.Api.Analyzers.Analyzers.Domain;
using Xunit;

namespace My.Api.Analyzers.Tests;

public class NoLoggingInDomainAnalyzerTests
{
    [Fact]
    public async Task ReportsError_WhenILoggerUsedInDomainProject()
    {
        var code = """
            namespace My.Api.Domain.Entities;

            public interface ILogger<T> { }

            public class Product
            {
                private readonly ILogger<Product> _logger;

                public Product(ILogger<Product> logger)
                {
                    _logger = logger;
                }
            }
            """;

        var test = new CSharpAnalyzerTest<NoLoggingInDomainAnalyzer, DefaultVerifier>
        {
            TestCode = code,
            SolutionTransforms =
            {
                (solution, projectId) =>
                {
                    var project = solution.GetProject(projectId)!;
                    return solution.WithProjectAssemblyName(projectId, "My.Api.Domain");
                }
            }
        };

        // Field declaration
        test.ExpectedDiagnostics.Add(
            new DiagnosticResult(DiagnosticIds.NoLoggingInDomain, DiagnosticSeverity.Error)
                .WithSpan(7, 5, 7, 47)
                .WithArguments("Product"));

        // Constructor parameter
        test.ExpectedDiagnostics.Add(
            new DiagnosticResult(DiagnosticIds.NoLoggingInDomain, DiagnosticSeverity.Error)
                .WithSpan(9, 20, 9, 43)
                .WithArguments("Product"));

        await test.RunAsync();
    }

    [Fact]
    public async Task DoesNotReport_WhenNotInDomainProject()
    {
        var code = """
            namespace My.Api.Application.Handlers;

            public interface ILogger<T> { }

            public class ProductHandler
            {
                private readonly ILogger<ProductHandler> _logger;

                public ProductHandler(ILogger<ProductHandler> logger)
                {
                    _logger = logger;
                }
            }
            """;

        var test = new CSharpAnalyzerTest<NoLoggingInDomainAnalyzer, DefaultVerifier>
        {
            TestCode = code,
            SolutionTransforms =
            {
                (solution, projectId) =>
                {
                    var project = solution.GetProject(projectId)!;
                    return solution.WithProjectAssemblyName(projectId, "My.Api.Application");
                }
            }
        };

        // Should not report any diagnostics since this is not a Domain project
        await test.RunAsync();
    }
}
