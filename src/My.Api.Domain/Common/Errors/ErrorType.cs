namespace My.Api.Domain.Common.Errors;

/// <summary>
/// Represents the type of error that occurred.
/// </summary>
public enum ErrorType
{
    Failure,
    Validation,
    NotFound,
    Conflict,
    Unauthorized
}
