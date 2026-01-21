using My.Api.Domain.Common.Errors;

namespace My.Api.Domain.Aggregates.Products;

/// <summary>
/// Domain-specific errors for Product operations.
/// </summary>
public static class ProductErrors
{
    public static Error NotFound(int id) => Error.NotFound(
        code: "Product.NotFound",
        description: $"Product with ID '{id}' was not found.");

    public static Error DuplicateName(string name) => Error.Conflict(
        code: "Product.DuplicateName",
        description: $"A product named '{name}' already exists.");

    public static Error InvalidPrice(decimal price) => Error.Validation(
        code: "Product.InvalidPrice",
        description: $"Price '{price}' is not valid. Price must be non-negative.");
}
