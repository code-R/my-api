namespace My.Api.Application.UseCases.Clients.Queries.GetClient;

/// <summary>
/// Data transfer object for Client.
/// </summary>
public record ClientDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string ClientIdentifier { get; init; } = string.Empty;
    public bool IsActive { get; init; }
}
