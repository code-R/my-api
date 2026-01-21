using My.Api.Application.UseCases.Products.Queries.GetProduct;
using My.Api.Domain.Common.Errors;
using MediatR;

namespace My.Api.Application.UseCases.Products.Commands.UpdateProduct;

/// <summary>
/// Command to update an existing product.
/// </summary>
public record UpdateProductCommand(
    int Id,
    string Name,
    decimal Price,
    string? Description) : IRequest<ErrorOr<ProductDto>>;
