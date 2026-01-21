using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace My.Api.Analyzers.Analyzers.Logging;

/// <summary>
/// Detects string interpolation in logging method calls.
/// Structured logging should use message templates, not interpolation.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class NoStringInterpolationInLoggingAnalyzer : DiagnosticAnalyzer
{
    private static readonly DiagnosticDescriptor Rule = new(
        id: DiagnosticIds.NoStringInterpolationInLogging,
        title: "No string interpolation in log messages",
        messageFormat: "Use structured logging parameters instead of string interpolation: change '$\"{{{0}}}\"' to '\"{{{1}}}\", {0}'",
        category: DiagnosticCategories.Logging,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "String interpolation in log messages prevents structured logging from working correctly. " +
                    "Use message templates with named placeholders instead.");

    private static readonly string[] LogMethodNames =
    [
        "LogTrace", "LogDebug", "LogInformation", "LogWarning", "LogError", "LogCritical", "Log"
    ];

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Rule];

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();

        context.RegisterSyntaxNodeAction(AnalyzeInvocation, SyntaxKind.InvocationExpression);
    }

    private static void AnalyzeInvocation(SyntaxNodeAnalysisContext context)
    {
        var invocation = (InvocationExpressionSyntax)context.Node;

        if (!IsLogMethod(invocation))
            return;

        var arguments = invocation.ArgumentList.Arguments;
        if (arguments.Count == 0)
            return;

        // Check each argument for interpolated strings
        foreach (var argument in arguments)
        {
            if (argument.Expression is InterpolatedStringExpressionSyntax interpolated)
            {
                var firstInterpolation = interpolated.Contents
                    .OfType<InterpolationSyntax>()
                    .FirstOrDefault();

                if (firstInterpolation is not null)
                {
                    var variableName = firstInterpolation.Expression.ToString();
                    var parameterName = ToPascalCase(variableName);

                    context.ReportDiagnostic(Diagnostic.Create(
                        Rule,
                        interpolated.GetLocation(),
                        variableName,
                        parameterName));
                }
            }
        }
    }

    private static bool IsLogMethod(InvocationExpressionSyntax invocation)
    {
        var methodName = invocation.Expression switch
        {
            MemberAccessExpressionSyntax memberAccess => memberAccess.Name.Identifier.Text,
            IdentifierNameSyntax identifier => identifier.Identifier.Text,
            _ => null
        };

        return methodName is not null && LogMethodNames.Contains(methodName);
    }

    private static string ToPascalCase(string input)
    {
        if (string.IsNullOrEmpty(input))
            return input;

        // Remove leading underscore if present
        if (input.StartsWith("_"))
            input = input.Substring(1);

        // Capitalize first letter
        return char.ToUpperInvariant(input[0]) + input.Substring(1);
    }
}
