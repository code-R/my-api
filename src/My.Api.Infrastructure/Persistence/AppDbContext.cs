using My.Api.Application.Common.Interfaces;
using My.Api.Domain.Aggregates.Clients;
using My.Api.Domain.Aggregates.Products;
using Microsoft.EntityFrameworkCore;

namespace My.Api.Infrastructure.Persistence;

/// <summary>
/// Entity Framework Core database context.
/// </summary>
public class AppDbContext : DbContext, IUnitOfWork
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
