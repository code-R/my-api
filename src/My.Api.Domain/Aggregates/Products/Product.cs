using My.Api.Domain.Common.Interfaces;

namespace My.Api.Domain.Aggregates.Products;

/// <summary>
/// Represents a product in the catalog.
/// This is an aggregate root for the product bounded context.
/// </summary>
public class Product : IAggregateRoot, IEntity<int>, IAuditable
{
    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public decimal Price { get; private set; }

    // IAuditable
    public DateTimeOffset CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTimeOffset? ModifiedAt { get; set; }
    public string? ModifiedBy { get; set; }

    private Product() { } // For EF Core

    public static Product Create(string name, decimal price, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Product name cannot be null or empty.", nameof(name));
        }

        if (price < 0)
        {
            throw new ArgumentException("Product price cannot be negative.", nameof(price));
        }

        return new Product
        {
            Name = name,
            Price = price,
            Description = description
        };
    }

    public void UpdateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Product name cannot be null or empty.", nameof(name));
        }

        Name = name;
    }

    public void UpdatePrice(decimal price)
    {
        if (price < 0)
        {
            throw new ArgumentException("Product price cannot be negative.", nameof(price));
        }

        Price = price;
    }

    public void UpdateDescription(string? description)
    {
        Description = description;
    }
}
