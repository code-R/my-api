using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace My.Api.Analyzers.Analyzers.Persistence;

/// <summary>
/// Detects SaveChanges/SaveChangesAsync calls in repository classes.
/// Repositories should not control the transaction boundary - that's the Unit of Work's job.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class RepositorySaveChangesAnalyzer : DiagnosticAnalyzer
{
    private static readonly DiagnosticDescriptor Rule = new(
        id: DiagnosticIds.RepositoryMustNotSaveChanges,
        title: "Repository must not call SaveChanges",
        messageFormat: "Repositories must not call SaveChanges; the Unit of Work controls when changes are persisted",
        category: DiagnosticCategories.Persistence,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "The Unit of Work pattern requires that repositories only track changes, " +
                    "while the Unit of Work commits them. This allows multiple operations to be grouped in a single transaction.");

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

        if (!IsSaveChangesCall(invocation))
            return;

        if (!IsInRepositoryClass(context))
            return;

        context.ReportDiagnostic(Diagnostic.Create(Rule, invocation.GetLocation()));
    }

    private static bool IsSaveChangesCall(InvocationExpressionSyntax invocation)
    {
        var methodName = invocation.Expression switch
        {
            MemberAccessExpressionSyntax memberAccess => memberAccess.Name.Identifier.Text,
            IdentifierNameSyntax identifier => identifier.Identifier.Text,
            _ => null
        };

        return methodName is "SaveChanges" or "SaveChangesAsync";
    }

    private static bool IsInRepositoryClass(SyntaxNodeAnalysisContext context)
    {
        var containingType = context.ContainingSymbol?.ContainingType;
        if (containingType is null)
            return false;

        var typeName = containingType.Name;

        // Check class name ends with Repository
        if (typeName.EndsWith("Repository", StringComparison.Ordinal))
            return true;

        // Check if implements IRepository interface
        foreach (var iface in containingType.AllInterfaces)
        {
            if (iface.Name.EndsWith("Repository", StringComparison.Ordinal))
                return true;
        }

        // Check file path as fallback
        var filePath = context.Node.SyntaxTree.FilePath;
        return filePath.Contains("Repository", StringComparison.OrdinalIgnoreCase) &&
               filePath.Contains("Repositories", StringComparison.OrdinalIgnoreCase);
    }
}
