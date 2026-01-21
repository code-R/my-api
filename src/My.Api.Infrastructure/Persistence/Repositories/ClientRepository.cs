using My.Api.Application.Common.Interfaces;
using My.Api.Domain.Aggregates.Clients;
using Microsoft.EntityFrameworkCore;

namespace My.Api.Infrastructure.Persistence.Repositories;

/// <summary>
/// Repository implementation for Client entities.
/// </summary>
public class ClientRepository : IClientRepository
{
    private readonly AppDbContext _context;

    public ClientRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Client?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Clients
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<Client?> GetByIdentifierAsync(string identifier, CancellationToken cancellationToken = default)
    {
        return await _context.Clients
            .FirstOrDefaultAsync(c => c.ClientIdentifier == identifier, cancellationToken);
    }

    public async Task<IReadOnlyList<Client>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Clients
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Client entity, CancellationToken cancellationToken = default)
    {
        await _context.Clients.AddAsync(entity, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Client entity, CancellationToken cancellationToken = default)
    {
        _context.Clients.Update(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Client entity, CancellationToken cancellationToken = default)
    {
        _context.Clients.Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        return await _context.Clients
            .AnyAsync(c => c.Name == name, cancellationToken);
    }

    public async Task<bool> ExistsByIdentifierAsync(string identifier, CancellationToken cancellationToken = default)
    {
        return await _context.Clients
            .AnyAsync(c => c.ClientIdentifier == identifier, cancellationToken);
    }
}
