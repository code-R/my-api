using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace My.Api.Analyzers.Analyzers.Cqrs;

/// <summary>
/// Ensures Commands and Queries return ErrorOr&lt;T&gt; for railway-oriented error handling.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ErrorOrReturnTypeAnalyzer : DiagnosticAnalyzer
{
    private static readonly DiagnosticDescriptor Rule = new(
        id: DiagnosticIds.CommandQueryMustReturnErrorOr,
        title: "Command/Query must return ErrorOr<T>",
        messageFormat: "'{0}' implements IRequest<{1}> but should implement IRequest<ErrorOr<{2}>> for railway-oriented error handling",
        category: DiagnosticCategories.Cqrs,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "Commands and Queries must return ErrorOr<T> to enable railway-oriented programming. " +
                    "This ensures consistent error handling throughout the application.");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Rule];

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();

        context.RegisterSyntaxNodeAction(AnalyzeTypeDeclaration, SyntaxKind.ClassDeclaration);
        context.RegisterSyntaxNodeAction(AnalyzeTypeDeclaration, SyntaxKind.RecordDeclaration);
    }

    private static void AnalyzeTypeDeclaration(SyntaxNodeAnalysisContext context)
    {
        var typeDeclaration = (TypeDeclarationSyntax)context.Node;
        var typeName = typeDeclaration.Identifier.Text;

        // Only check types that look like Commands or Queries
        if (!typeName.EndsWith("Command") && !typeName.EndsWith("Query"))
            return;

        if (typeDeclaration.BaseList is null)
            return;

        foreach (var baseType in typeDeclaration.BaseList.Types)
        {
            if (baseType.Type is not GenericNameSyntax genericName)
                continue;

            // Check for IRequest<T>
            if (genericName.Identifier.Text != "IRequest")
                continue;

            var typeArguments = genericName.TypeArgumentList.Arguments;
            if (typeArguments.Count != 1)
                continue;

            var returnType = typeArguments[0];

            // Check if return type is already ErrorOr<T>
            if (returnType is GenericNameSyntax errorOrType &&
                errorOrType.Identifier.Text == "ErrorOr")
            {
                // Already using ErrorOr, good!
                continue;
            }

            // Not using ErrorOr - report diagnostic
            var suggestedType = returnType.ToString();
            if (suggestedType == "Unit")
            {
                suggestedType = "Success";
            }

            context.ReportDiagnostic(Diagnostic.Create(
                Rule,
                baseType.GetLocation(),
                typeName,
                returnType.ToString(),
                suggestedType));
        }
    }
}
