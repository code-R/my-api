using My.Api.Domain.Common.Errors;
using MediatR;

namespace My.Api.Application.UseCases.Products.Queries.GetProduct;

/// <summary>
/// Query to get a product by ID.
/// </summary>
public record GetProductQuery(int Id) : IRequest<ErrorOr<ProductDto>>;
