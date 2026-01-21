using My.Api.Application.UseCases.Products.Queries.GetProduct;
using My.Api.Domain.Common.Errors;
using MediatR;

namespace My.Api.Application.UseCases.Products.Queries.GetProducts;

/// <summary>
/// Query to get all products.
/// </summary>
public record GetProductsQuery : IRequest<ErrorOr<IReadOnlyList<ProductDto>>>;
