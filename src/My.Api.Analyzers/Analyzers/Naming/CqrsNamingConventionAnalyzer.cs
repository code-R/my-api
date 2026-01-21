using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace My.Api.Analyzers.Analyzers.Naming;

/// <summary>
/// Enforces CQRS naming conventions for Commands, Queries, and Handlers.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class CqrsNamingConventionAnalyzer : DiagnosticAnalyzer
{
    private static readonly DiagnosticDescriptor CommandRule = new(
        id: DiagnosticIds.CommandMustEndWithCommand,
        title: "Command must end with 'Command'",
        messageFormat: "'{0}' implements IRequest but appears to be a command so rename it to end with 'Command'",
        category: DiagnosticCategories.Naming,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "Command classes that implement IRequest should follow the naming convention of ending with 'Command'.");

    private static readonly DiagnosticDescriptor QueryRule = new(
        id: DiagnosticIds.QueryMustEndWithQuery,
        title: "Query must end with 'Query'",
        messageFormat: "'{0}' implements IRequest but appears to be a query so rename it to end with 'Query'",
        category: DiagnosticCategories.Naming,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "Query classes that implement IRequest should follow the naming convention of ending with 'Query'.");

    private static readonly DiagnosticDescriptor HandlerRule = new(
        id: DiagnosticIds.HandlerMustEndWithHandler,
        title: "Handler must end with 'Handler'",
        messageFormat: "'{0}' implements IRequestHandler but does not end with 'Handler' so rename it to '{0}Handler'",
        category: DiagnosticCategories.Naming,
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "Handler classes that implement IRequestHandler should follow the naming convention of ending with 'Handler'.");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
        [CommandRule, QueryRule, HandlerRule];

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

        if (typeDeclaration.BaseList is null)
            return;

        foreach (var baseType in typeDeclaration.BaseList.Types)
        {
            AnalyzeBaseType(context, typeDeclaration, typeName, baseType);
        }
    }

    private static void AnalyzeBaseType(
        SyntaxNodeAnalysisContext context,
        TypeDeclarationSyntax typeDeclaration,
        string typeName,
        BaseTypeSyntax baseType)
    {
        if (baseType.Type is not GenericNameSyntax genericName)
            return;

        var interfaceName = genericName.Identifier.Text;

        // Check IRequest<T> implementations (Commands and Queries)
        if (interfaceName == "IRequest")
        {
            CheckRequestNaming(context, typeDeclaration, typeName);
            return;
        }

        // Check IRequestHandler<,> implementations
        if (interfaceName == "IRequestHandler")
        {
            if (!typeName.EndsWith("Handler"))
            {
                context.ReportDiagnostic(Diagnostic.Create(
                    HandlerRule,
                    typeDeclaration.Identifier.GetLocation(),
                    typeName));
            }
        }
    }

    private static void CheckRequestNaming(
        SyntaxNodeAnalysisContext context,
        TypeDeclarationSyntax typeDeclaration,
        string typeName)
    {
        // Skip if already properly named
        if (typeName.EndsWith("Command") || typeName.EndsWith("Query"))
            return;

        // Heuristic: If in UseCases/Commands folder or has "Create", "Update", "Delete" etc., it's a Command
        var filePath = typeDeclaration.SyntaxTree.FilePath;
        var isCommand = IsLikelyCommand(typeName, filePath);
        var isQuery = IsLikelyQuery(typeName, filePath);

        if (isCommand && !typeName.EndsWith("Command"))
        {
            context.ReportDiagnostic(Diagnostic.Create(
                CommandRule,
                typeDeclaration.Identifier.GetLocation(),
                typeName));
        }
        else if (isQuery && !typeName.EndsWith("Query"))
        {
            context.ReportDiagnostic(Diagnostic.Create(
                QueryRule,
                typeDeclaration.Identifier.GetLocation(),
                typeName));
        }
    }

    private static bool IsLikelyCommand(string typeName, string filePath)
    {
        // Check file path
        if (filePath.Contains("Commands", StringComparison.OrdinalIgnoreCase))
            return true;

        // Check common command prefixes
        var commandPrefixes = new[] { "Create", "Update", "Delete", "Add", "Remove", "Set", "Change", "Execute" };
        return commandPrefixes.Any(prefix => typeName.StartsWith(prefix, StringComparison.Ordinal));
    }

    private static bool IsLikelyQuery(string typeName, string filePath)
    {
        // Check file path
        if (filePath.Contains("Queries", StringComparison.OrdinalIgnoreCase))
            return true;

        // Check common query prefixes
        var queryPrefixes = new[] { "Get", "Find", "List", "Search", "Fetch", "Load", "Retrieve" };
        return queryPrefixes.Any(prefix => typeName.StartsWith(prefix, StringComparison.Ordinal));
    }
}
