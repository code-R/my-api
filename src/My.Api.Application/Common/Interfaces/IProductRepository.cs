using My.Api.Domain.Aggregates.Products;

namespace My.Api.Application.Common.Interfaces;

/// <summary>
/// Repository interface for Product entities.
/// </summary>
public interface IProductRepository : IRepository<Product>
{
    Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default);
}
