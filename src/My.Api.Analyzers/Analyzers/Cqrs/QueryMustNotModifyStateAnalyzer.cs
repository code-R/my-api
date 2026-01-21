using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace My.Api.Analyzers.Analyzers.Cqrs;

/// <summary>
/// Ensures Query handlers do not call SaveChanges.
/// Queries should be read-only operations.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class QueryMustNotModifyStateAnalyzer : DiagnosticAnalyzer
{
    private static readonly DiagnosticDescriptor Rule = new(
        id: DiagnosticIds.QueryMustNotModifyState,
        title: "Query handler must not modify state",
        messageFormat: "Query handler '{0}' must not call SaveChanges because queries should be read-only",
        category: DiagnosticCategories.Cqrs,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "Query handlers should be read-only and must not modify state. " +
                    "If state modification is needed, use a Command instead.");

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

        var queryHandlerName = GetContainingQueryHandlerName(invocation);
        if (queryHandlerName is null)
            return;

        context.ReportDiagnostic(Diagnostic.Create(Rule, invocation.GetLocation(), queryHandlerName));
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

    private static string? GetContainingQueryHandlerName(SyntaxNode node)
    {
        var parent = node.Parent;
        while (parent is not null)
        {
            if (parent is ClassDeclarationSyntax classDecl)
            {
                var className = classDecl.Identifier.Text;

                // Check if it's a query handler (handles a Query type)
                if (className.Contains("Query") && className.EndsWith("Handler"))
                    return className;

                // Also check base types for IRequestHandler<SomethingQuery, ...>
                if (classDecl.BaseList is not null)
                {
                    foreach (var baseType in classDecl.BaseList.Types)
                    {
                        if (baseType.Type is GenericNameSyntax genericName &&
                            genericName.Identifier.Text == "IRequestHandler" &&
                            genericName.TypeArgumentList.Arguments.Count >= 1)
                        {
                            var firstArg = genericName.TypeArgumentList.Arguments[0].ToString();
                            if (firstArg.EndsWith("Query"))
                                return className;
                        }
                    }
                }
            }
            parent = parent.Parent;
        }
        return null;
    }
}
