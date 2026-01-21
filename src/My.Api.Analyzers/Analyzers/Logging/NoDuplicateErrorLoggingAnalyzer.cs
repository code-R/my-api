using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace My.Api.Analyzers.Analyzers.Logging;

/// <summary>
/// Detects the pattern of logging an error and then rethrowing it.
/// This causes duplicate log entries since the boundary layer will also log.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class NoDuplicateErrorLoggingAnalyzer : DiagnosticAnalyzer
{
    private static readonly DiagnosticDescriptor Rule = new(
        id: DiagnosticIds.NoDuplicateErrorLogging,
        title: "No duplicate error logging",
        messageFormat: "Avoid logging an error and then rethrowing; either handle the exception or let it propagate to the boundary for logging",
        category: DiagnosticCategories.Logging,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "Logging an exception and then rethrowing it causes duplicate log entries. " +
                    "Let exceptions propagate to the boundary layer where they should be logged once.");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Rule];

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();

        context.RegisterSyntaxNodeAction(AnalyzeCatchClause, SyntaxKind.CatchClause);
    }

    private static void AnalyzeCatchClause(SyntaxNodeAnalysisContext context)
    {
        var catchClause = (CatchClauseSyntax)context.Node;

        if (catchClause.Block is null)
            return;

        // Skip boundary layers (behaviors, middleware) - they ARE the logging boundary
        if (IsInBoundaryLayer(context))
            return;

        var statements = catchClause.Block.Statements;

        var hasLogError = false;
        var hasThrow = false;
        ExpressionStatementSyntax? logStatement = null;

        foreach (var statement in statements)
        {
            // Check for LogError call
            if (statement is ExpressionStatementSyntax expressionStatement &&
                expressionStatement.Expression is InvocationExpressionSyntax invocation &&
                IsLogErrorMethod(invocation))
            {
                hasLogError = true;
                logStatement = expressionStatement;
            }

            // Check for throw statement (rethrow)
            if (statement is ThrowStatementSyntax throwStatement)
            {
                // Both 'throw;' (rethrow) and 'throw ex;' count
                hasThrow = true;
            }
        }

        if (hasLogError && hasThrow && logStatement is not null)
        {
            context.ReportDiagnostic(Diagnostic.Create(Rule, logStatement.GetLocation()));
        }
    }

    private static bool IsLogErrorMethod(InvocationExpressionSyntax invocation)
    {
        var methodName = invocation.Expression switch
        {
            MemberAccessExpressionSyntax memberAccess => memberAccess.Name.Identifier.Text,
            IdentifierNameSyntax identifier => identifier.Identifier.Text,
            _ => null
        };

        return methodName is "LogError" or "LogCritical";
    }

    private static bool IsInBoundaryLayer(SyntaxNodeAnalysisContext context)
    {
        var containingType = context.ContainingSymbol?.ContainingType;
        if (containingType is null)
            return false;

        var typeName = containingType.Name;

        // Pipeline behaviors are boundary layers
        if (typeName.EndsWith("Behavior") || typeName.Contains("Behavior"))
            return true;

        // Middleware is a boundary layer
        if (typeName.EndsWith("Middleware") || typeName.Contains("Middleware"))
            return true;

        // Check interfaces for IPipelineBehavior
        foreach (var iface in containingType.AllInterfaces)
        {
            if (iface.Name == "IPipelineBehavior" || iface.Name.StartsWith("IPipelineBehavior"))
                return true;
        }

        // Exception handlers/filters are boundary layers
        if (typeName.Contains("ExceptionHandler") || typeName.Contains("ExceptionFilter"))
            return true;

        return false;
    }
}
