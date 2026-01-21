namespace My.Api.Application.Common.Interfaces;

/// <summary>
/// Interface for accessing information about the currently authenticated user.
/// </summary>
public interface ICurrentUserService
{
    string? UserId { get; }
    string? UserName { get; }
    int? TenantId { get; }
    bool IsAuthenticated { get; }
    IEnumerable<string> Roles { get; }
    bool IsInRole(string role);
}
