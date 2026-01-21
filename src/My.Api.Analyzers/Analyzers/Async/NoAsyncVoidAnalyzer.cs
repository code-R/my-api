using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace My.Api.Analyzers.Analyzers.Async;

/// <summary>
/// Detects async void methods (except event handlers).
/// Async void prevents proper exception handling.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class NoAsyncVoidAnalyzer : DiagnosticAnalyzer
{
    private static readonly DiagnosticDescriptor Rule = new(
        id: DiagnosticIds.NoAsyncVoid,
        title: "Avoid async void",
        messageFormat: "Method '{0}' is async void; use async Task instead to allow proper exception handling and await support",
        category: DiagnosticCategories.Async,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "Async void methods cannot be awaited and exceptions thrown in them cannot be caught. " +
                    "Use async Task instead. Event handlers are the only exception.");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Rule];

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();

        context.RegisterSyntaxNodeAction(AnalyzeMethodDeclaration, SyntaxKind.MethodDeclaration);
    }

    private static void AnalyzeMethodDeclaration(SyntaxNodeAnalysisContext context)
    {
        var methodDeclaration = (MethodDeclarationSyntax)context.Node;

        // Check if method is async
        if (!methodDeclaration.Modifiers.Any(m => m.IsKind(SyntaxKind.AsyncKeyword)))
            return;

        // Check if return type is void
        if (methodDeclaration.ReturnType is not PredefinedTypeSyntax predefinedType ||
            !predefinedType.Keyword.IsKind(SyntaxKind.VoidKeyword))
            return;

        // Allow event handlers (methods with specific signatures)
        if (IsLikelyEventHandler(methodDeclaration))
            return;

        var methodName = methodDeclaration.Identifier.Text;
        context.ReportDiagnostic(Diagnostic.Create(Rule, methodDeclaration.Identifier.GetLocation(), methodName));
    }

    private static bool IsLikelyEventHandler(MethodDeclarationSyntax method)
    {
        var parameters = method.ParameterList.Parameters;

        // Standard event handler pattern: (object sender, EventArgs e)
        if (parameters.Count == 2)
        {
            var firstParam = parameters[0].Type?.ToString();
            var secondParam = parameters[1].Type?.ToString();

            // Check for EventArgs or derived types
            if (firstParam == "object" && secondParam is not null &&
                (secondParam.EndsWith("EventArgs") || secondParam == "EventArgs"))
            {
                return true;
            }
        }

        // Common event handler naming patterns
        var methodName = method.Identifier.Text;
        if (methodName.StartsWith("On") ||
            methodName.EndsWith("Handler") ||
            methodName.Contains("_Click") ||
            methodName.Contains("_Changed") ||
            methodName.Contains("_Loaded"))
        {
            return true;
        }

        return false;
    }
}
