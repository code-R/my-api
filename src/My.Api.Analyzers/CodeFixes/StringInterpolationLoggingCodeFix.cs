using System.Collections.Immutable;
using System.Composition;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace My.Api.Analyzers.CodeFixes;

/// <summary>
/// Provides a code fix for MYAPI201: converts string interpolation to structured logging.
/// Example: $"Processing {id}" → "Processing {Id}", id
/// </summary>
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(StringInterpolationLoggingCodeFix))]
[Shared]
public sealed class StringInterpolationLoggingCodeFix : CodeFixProvider
{
    public override ImmutableArray<string> FixableDiagnosticIds =>
        [DiagnosticIds.NoStringInterpolationInLogging];

    public override FixAllProvider GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;

    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken);
        if (root is null)
            return;

        var diagnostic = context.Diagnostics.First();
        var diagnosticSpan = diagnostic.Location.SourceSpan;

        var interpolatedString = root.FindNode(diagnosticSpan) as InterpolatedStringExpressionSyntax;
        if (interpolatedString is null)
            return;

        context.RegisterCodeFix(
            CodeAction.Create(
                title: "Convert to structured logging",
                createChangedDocument: ct => ConvertToStructuredLoggingAsync(context.Document, interpolatedString, ct),
                equivalenceKey: nameof(StringInterpolationLoggingCodeFix)),
            diagnostic);
    }

    private static async Task<Document> ConvertToStructuredLoggingAsync(
        Document document,
        InterpolatedStringExpressionSyntax interpolatedString,
        CancellationToken cancellationToken)
    {
        var root = await document.GetSyntaxRootAsync(cancellationToken);
        if (root is null)
            return document;

        // Find the parent invocation
        var invocation = interpolatedString.Ancestors()
            .OfType<InvocationExpressionSyntax>()
            .FirstOrDefault();

        if (invocation is null)
            return document;

        // Build the message template and arguments
        var (messageTemplate, arguments) = BuildStructuredLogCall(interpolatedString);

        // Create new argument list
        var existingArgs = invocation.ArgumentList.Arguments;
        var newArgs = new List<ArgumentSyntax>();

        var replacedInterpolation = false;
        foreach (var arg in existingArgs)
        {
            if (arg.Expression == interpolatedString)
            {
                // Replace interpolated string with message template
                newArgs.Add(SyntaxFactory.Argument(
                    SyntaxFactory.LiteralExpression(
                        SyntaxKind.StringLiteralExpression,
                        SyntaxFactory.Literal(messageTemplate))));

                // Add arguments for each interpolation
                foreach (var argExpression in arguments)
                {
                    newArgs.Add(SyntaxFactory.Argument(argExpression));
                }
                replacedInterpolation = true;
            }
            else
            {
                newArgs.Add(arg);
            }
        }

        if (!replacedInterpolation)
            return document;

        var newArgumentList = SyntaxFactory.ArgumentList(
            SyntaxFactory.SeparatedList(newArgs));

        var newInvocation = invocation.WithArgumentList(newArgumentList);

        var newRoot = root.ReplaceNode(invocation, newInvocation);
        return document.WithSyntaxRoot(newRoot);
    }

    private static (string MessageTemplate, List<ExpressionSyntax> Arguments) BuildStructuredLogCall(
        InterpolatedStringExpressionSyntax interpolatedString)
    {
        var templateBuilder = new StringBuilder();
        var arguments = new List<ExpressionSyntax>();

        foreach (var content in interpolatedString.Contents)
        {
            switch (content)
            {
                case InterpolatedStringTextSyntax text:
                    templateBuilder.Append(text.TextToken.Text);
                    break;

                case InterpolationSyntax interpolation:
                    var expression = interpolation.Expression;
                    var paramName = GetParameterName(expression);
                    templateBuilder.Append('{').Append(paramName).Append('}');
                    arguments.Add(expression);
                    break;
            }
        }

        return (templateBuilder.ToString(), arguments);
    }

    private static string GetParameterName(ExpressionSyntax expression)
    {
        var name = expression.ToString();

        // Remove leading underscore
        if (name.StartsWith("_"))
            name = name.Substring(1);

        // Handle member access: obj.Property → Property
        if (name.Contains("."))
            name = name.Split('.').Last();

        // Convert to PascalCase
        if (name.Length > 0)
            name = char.ToUpperInvariant(name[0]) + name.Substring(1);

        return name;
    }
}
