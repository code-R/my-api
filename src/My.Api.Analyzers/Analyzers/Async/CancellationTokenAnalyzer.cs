using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace My.Api.Analyzers.Analyzers.Async;

/// <summary>
/// Detects async method calls that don't pass CancellationToken when one is available.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class CancellationTokenAnalyzer : DiagnosticAnalyzer
{
    private static readonly DiagnosticDescriptor Rule = new(
        id: DiagnosticIds.AsyncMethodMustPassCancellationToken,
        title: "Async method should pass CancellationToken",
        messageFormat: "Async call to '{0}' should pass the available CancellationToken for graceful shutdown support",
        category: DiagnosticCategories.Async,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "Async methods should propagate CancellationToken to support graceful shutdown and request cancellation.");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Rule];

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();

        context.RegisterSyntaxNodeAction(AnalyzeAwaitExpression, SyntaxKind.AwaitExpression);
    }

    private static void AnalyzeAwaitExpression(SyntaxNodeAnalysisContext context)
    {
        var awaitExpression = (AwaitExpressionSyntax)context.Node;

        // Find the invocation being awaited
        var invocation = awaitExpression.Expression switch
        {
            InvocationExpressionSyntax inv => inv,
            // Handle ConfigureAwait: someMethod().ConfigureAwait(false)
            MemberAccessExpressionSyntax { Expression: InvocationExpressionSyntax inv } => inv,
            _ => null
        };

        if (invocation is null)
            return;

        var methodName = GetMethodName(invocation);
        if (methodName is null || !methodName.EndsWith("Async"))
            return;

        // Check if CancellationToken is available in scope
        if (!HasCancellationTokenInScope(context, awaitExpression))
            return;

        // Check if CancellationToken is already being passed
        if (IsCancellationTokenPassed(invocation, context))
            return;

        // Check if the method has an overload that accepts CancellationToken
        var methodSymbol = context.SemanticModel.GetSymbolInfo(invocation).Symbol as IMethodSymbol;
        if (methodSymbol is null)
            return;

        // Check if any overload accepts CancellationToken
        var containingType = methodSymbol.ContainingType;
        if (containingType is null)
            return;

        var hasOverloadWithToken = containingType
            .GetMembers(methodSymbol.Name)
            .OfType<IMethodSymbol>()
            .Any(m => m.Parameters.Any(p =>
                p.Type.Name == "CancellationToken" ||
                p.Type.ToDisplayString() == "System.Threading.CancellationToken"));

        if (hasOverloadWithToken)
        {
            context.ReportDiagnostic(Diagnostic.Create(Rule, invocation.GetLocation(), methodName));
        }
    }

    private static string? GetMethodName(InvocationExpressionSyntax invocation)
    {
        return invocation.Expression switch
        {
            MemberAccessExpressionSyntax memberAccess => memberAccess.Name.Identifier.Text,
            IdentifierNameSyntax identifier => identifier.Identifier.Text,
            _ => null
        };
    }

    private static bool HasCancellationTokenInScope(SyntaxNodeAnalysisContext context, SyntaxNode node)
    {
        // Look for CancellationToken in method parameters
        var method = node.Ancestors().OfType<MethodDeclarationSyntax>().FirstOrDefault();
        if (method is null)
            return false;

        foreach (var parameter in method.ParameterList.Parameters)
        {
            var typeName = parameter.Type?.ToString();
            if (typeName is "CancellationToken" or "System.Threading.CancellationToken")
                return true;
        }

        return false;
    }

    private static bool IsCancellationTokenPassed(InvocationExpressionSyntax invocation, SyntaxNodeAnalysisContext context)
    {
        foreach (var argument in invocation.ArgumentList.Arguments)
        {
            var typeInfo = context.SemanticModel.GetTypeInfo(argument.Expression);
            if (typeInfo.Type?.Name == "CancellationToken" ||
                typeInfo.Type?.ToDisplayString() == "System.Threading.CancellationToken")
            {
                return true;
            }
        }
        return false;
    }
}
