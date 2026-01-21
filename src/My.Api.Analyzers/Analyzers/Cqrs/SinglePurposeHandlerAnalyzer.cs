using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace My.Api.Analyzers.Analyzers.Cqrs;

/// <summary>
/// Ensures handlers only implement a single IRequestHandler interface.
/// Each handler should have a single responsibility.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class SinglePurposeHandlerAnalyzer : DiagnosticAnalyzer
{
    private static readonly DiagnosticDescriptor Rule = new(
        id: DiagnosticIds.HandlerMustBeSinglePurpose,
        title: "Handler must be single-purpose",
        messageFormat: "'{0}' implements {1} IRequestHandler interfaces but handlers should only handle one request type",
        category: DiagnosticCategories.Cqrs,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "Each handler should implement only one IRequestHandler<,> interface. " +
                    "This ensures single responsibility and makes handlers easier to test and maintain.");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Rule];

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();

        context.RegisterSyntaxNodeAction(AnalyzeTypeDeclaration, SyntaxKind.ClassDeclaration);
    }

    private static void AnalyzeTypeDeclaration(SyntaxNodeAnalysisContext context)
    {
        var classDeclaration = (ClassDeclarationSyntax)context.Node;
        var typeName = classDeclaration.Identifier.Text;

        // Only check types that look like handlers
        if (!typeName.EndsWith("Handler"))
            return;

        if (classDeclaration.BaseList is null)
            return;

        var handlerInterfaceCount = 0;

        foreach (var baseType in classDeclaration.BaseList.Types)
        {
            var typeSyntax = baseType.Type;

            // Check for IRequestHandler<,>
            if (typeSyntax is GenericNameSyntax genericName &&
                genericName.Identifier.Text == "IRequestHandler")
            {
                handlerInterfaceCount++;
            }
        }

        if (handlerInterfaceCount > 1)
        {
            context.ReportDiagnostic(Diagnostic.Create(
                Rule,
                classDeclaration.Identifier.GetLocation(),
                typeName,
                handlerInterfaceCount));
        }
    }
}
