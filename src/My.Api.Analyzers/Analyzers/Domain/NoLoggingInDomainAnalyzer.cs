using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace My.Api.Analyzers.Analyzers.Domain;

/// <summary>
/// Detects usage of ILogger in the Domain layer.
/// Domain must remain pure - no logging dependencies.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class NoLoggingInDomainAnalyzer : DiagnosticAnalyzer
{
    private static readonly DiagnosticDescriptor Rule = new(
        id: DiagnosticIds.NoLoggingInDomain,
        title: "No logging in Domain layer",
        messageFormat: "Domain layer must not use logging; remove ILogger dependency from '{0}'",
        category: DiagnosticCategories.Architecture,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "The Domain layer should remain pure and free of infrastructure concerns like logging. " +
                    "Logging should be done at the Application or Infrastructure layer boundaries.");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Rule];

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();

        context.RegisterSyntaxNodeAction(AnalyzeFieldDeclaration, SyntaxKind.FieldDeclaration);
        context.RegisterSyntaxNodeAction(AnalyzePropertyDeclaration, SyntaxKind.PropertyDeclaration);
        context.RegisterSyntaxNodeAction(AnalyzeParameter, SyntaxKind.Parameter);
    }

    private static void AnalyzeFieldDeclaration(SyntaxNodeAnalysisContext context)
    {
        if (!IsInDomainProject(context))
            return;

        var fieldDeclaration = (FieldDeclarationSyntax)context.Node;
        var typeName = fieldDeclaration.Declaration.Type.ToString();

        if (IsLoggerType(typeName))
        {
            var containingType = GetContainingTypeName(fieldDeclaration);
            context.ReportDiagnostic(Diagnostic.Create(Rule, fieldDeclaration.GetLocation(), containingType));
        }
    }

    private static void AnalyzePropertyDeclaration(SyntaxNodeAnalysisContext context)
    {
        if (!IsInDomainProject(context))
            return;

        var propertyDeclaration = (PropertyDeclarationSyntax)context.Node;
        var typeName = propertyDeclaration.Type.ToString();

        if (IsLoggerType(typeName))
        {
            var containingType = GetContainingTypeName(propertyDeclaration);
            context.ReportDiagnostic(Diagnostic.Create(Rule, propertyDeclaration.GetLocation(), containingType));
        }
    }

    private static void AnalyzeParameter(SyntaxNodeAnalysisContext context)
    {
        if (!IsInDomainProject(context))
            return;

        var parameter = (ParameterSyntax)context.Node;
        var typeName = parameter.Type?.ToString();

        if (typeName is not null && IsLoggerType(typeName))
        {
            var containingType = GetContainingTypeName(parameter);
            context.ReportDiagnostic(Diagnostic.Create(Rule, parameter.GetLocation(), containingType));
        }
    }

    private static bool IsInDomainProject(SyntaxNodeAnalysisContext context)
    {
        var assemblyName = context.Compilation.AssemblyName;
        return assemblyName is not null &&
               assemblyName.Contains("Domain", StringComparison.OrdinalIgnoreCase) &&
               !assemblyName.Contains("Test", StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsLoggerType(string typeName)
    {
        return typeName.Contains("ILogger") ||
               typeName.Contains("Logger<") ||
               typeName.Contains("ILoggerFactory");
    }

    private static string GetContainingTypeName(SyntaxNode node)
    {
        var parent = node.Parent;
        while (parent is not null)
        {
            if (parent is TypeDeclarationSyntax typeDecl)
                return typeDecl.Identifier.Text;
            parent = parent.Parent;
        }
        return "unknown";
    }
}
