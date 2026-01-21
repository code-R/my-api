namespace My.Api.Analyzers;

/// <summary>
/// Centralized diagnostic IDs for all analyzers.
/// </summary>
public static class DiagnosticIds
{
    // Domain Layer Rules (100-199)
    public const string NoLoggingInDomain = "MYAPI101";

    // Logging Rules (200-299)
    public const string NoStringInterpolationInLogging = "MYAPI201";
    public const string NoDuplicateErrorLogging = "MYAPI202";

    // Persistence Rules (300-399)
    public const string RepositoryMustNotSaveChanges = "MYAPI301";

    // CQRS Rules (400-499)
    public const string CommandQueryMustReturnErrorOr = "MYAPI401";
    public const string HandlerMustBeSinglePurpose = "MYAPI402";
    public const string QueryMustNotModifyState = "MYAPI403";

    // Async Rules (500-599)
    public const string AsyncMethodMustPassCancellationToken = "MYAPI501";
    public const string NoAsyncVoid = "MYAPI502";

    // Naming Rules (600-699)
    public const string CommandMustEndWithCommand = "MYAPI601";
    public const string QueryMustEndWithQuery = "MYAPI602";
    public const string HandlerMustEndWithHandler = "MYAPI603";

    // Controller Rules (700-799)
    public const string NoHardcodedStatusCode = "MYAPI701";
}
