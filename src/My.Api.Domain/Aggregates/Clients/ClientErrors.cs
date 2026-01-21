using My.Api.Domain.Common.Errors;

namespace My.Api.Domain.Aggregates.Clients;

/// <summary>
/// Domain-specific errors for Client operations.
/// </summary>
public static class ClientErrors
{
    public static Error NotFound(int id) => Error.NotFound(
        code: "Client.NotFound",
        description: $"Client with ID '{id}' was not found.");

    public static Error NotFoundByIdentifier(string identifier) => Error.NotFound(
        code: "Client.NotFoundByIdentifier",
        description: $"Client with identifier '{identifier}' was not found.");

    public static Error DuplicateName(string name) => Error.Conflict(
        code: "Client.DuplicateName",
        description: $"A client named '{name}' already exists.");

    public static Error DuplicateIdentifier(string identifier) => Error.Conflict(
        code: "Client.DuplicateIdentifier",
        description: $"A client with identifier '{identifier}' already exists.");

    public static Error InvalidStatus(string status) => Error.Validation(
        code: "Client.InvalidStatus",
        description: $"'{status}' is not a valid client status.");

    public static Error CannotDelete(int id) => Error.Conflict(
        code: "Client.CannotDelete",
        description: $"Client with ID '{id}' cannot be deleted because it has associated data.");
}
