using My.Api.Application.UseCases.Products.Queries.GetProduct;
using My.Api.Domain.Common.Errors;
using MediatR;

namespace My.Api.Application.UseCases.Products.Commands.CreateProduct;

/// <summary>
/// Command to create a new product.
/// </summary>
public record CreateProductCommand(
    string Name,
    decimal Price,
    string? Description = null) : IRequest<ErrorOr<ProductDto>>;
