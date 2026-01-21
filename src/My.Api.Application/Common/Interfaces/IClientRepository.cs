using My.Api.Domain.Aggregates.Clients;

namespace My.Api.Application.Common.Interfaces;

/// <summary>
/// Repository interface for Client entities.
/// </summary>
public interface IClientRepository : IRepository<Client>
{
    Task<Client?> GetByIdentifierAsync(string identifier, CancellationToken cancellationToken = default);
    Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default);
    Task<bool> ExistsByIdentifierAsync(string identifier, CancellationToken cancellationToken = default);
}
