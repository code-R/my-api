using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace My.Api.Analyzers.Analyzers.Controllers;

/// <summary>
/// Detects hardcoded StatusCode(int) calls in controllers.
/// Use typed methods like NotFound(), BadRequest() instead.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class NoHardcodedStatusCodeAnalyzer : DiagnosticAnalyzer
{
    private static readonly DiagnosticDescriptor Rule = new(
        id: DiagnosticIds.NoHardcodedStatusCode,
        title: "No hardcoded StatusCode",
        messageFormat: "Use typed status code method instead of StatusCode({0}); suggested alternative: {1}",
        category: DiagnosticCategories.Controllers,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "Avoid hardcoded StatusCode(int) calls. Use typed methods like NotFound(), BadRequest(), " +
                    "Ok(), etc. for better readability and IDE support.");

    private static readonly Dictionary<int, string> StatusCodeSuggestions = new()
    {
        { 200, "Ok()" },
        { 201, "CreatedAtAction(...)" },
        { 202, "Accepted()" },
        { 204, "NoContent()" },
        { 400, "BadRequest()" },
        { 401, "Unauthorized()" },
        { 403, "Forbid()" },
        { 404, "NotFound()" },
        { 409, "Conflict()" },
        { 422, "UnprocessableEntity()" },
        { 500, "Problem() or StatusCode(500) with ObjectResult" }
    };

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

        var methodName = invocation.Expression switch
        {
            IdentifierNameSyntax identifier => identifier.Identifier.Text,
            MemberAccessExpressionSyntax memberAccess => memberAccess.Name.Identifier.Text,
            _ => null
        };

        if (methodName != "StatusCode")
            return;

        // Verify we're in a controller
        if (!IsInController(context))
            return;

        var arguments = invocation.ArgumentList.Arguments;
        if (arguments.Count == 0)
            return;

        // Check if first argument is a numeric literal
        var firstArg = arguments[0].Expression;
        if (firstArg is not LiteralExpressionSyntax literal ||
            !literal.IsKind(SyntaxKind.NumericLiteralExpression))
            return;

        if (!int.TryParse(literal.Token.ValueText, out var statusCode))
            return;

        var suggestion = StatusCodeSuggestions.TryGetValue(statusCode, out var s)
            ? s
            : "Use a typed method if available";

        context.ReportDiagnostic(Diagnostic.Create(
            Rule,
            invocation.GetLocation(),
            statusCode,
            suggestion));
    }

    private static bool IsInController(SyntaxNodeAnalysisContext context)
    {
        var containingType = context.ContainingSymbol?.ContainingType;
        if (containingType is null)
            return false;

        // Check class name
        if (containingType.Name.EndsWith("Controller"))
            return true;

        // Check base types
        var baseType = containingType.BaseType;
        while (baseType is not null)
        {
            if (baseType.Name is "Controller" or "ControllerBase")
                return true;
            baseType = baseType.BaseType;
        }

        // Check for [ApiController] attribute
        foreach (var attr in containingType.GetAttributes())
        {
            if (attr.AttributeClass?.Name is "ApiControllerAttribute" or "ApiController")
                return true;
        }

        return false;
    }
}
