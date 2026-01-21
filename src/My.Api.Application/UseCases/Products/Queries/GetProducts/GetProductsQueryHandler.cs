using My.Api.Application.Common.Interfaces;
using My.Api.Application.UseCases.Products.Queries.GetProduct;
using My.Api.Domain.Common.Errors;
using Mapster;
using MediatR;

namespace My.Api.Application.UseCases.Products.Queries.GetProducts;

/// <summary>
/// Handler for GetProductsQuery.
/// </summary>
public class GetProductsQueryHandler : IRequestHandler<GetProductsQuery, ErrorOr<IReadOnlyList<ProductDto>>>
{
    private readonly IProductRepository _repository;

    public GetProductsQueryHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<ErrorOr<IReadOnlyList<ProductDto>>> Handle(GetProductsQuery query, CancellationToken cancellationToken)
    {
        var products = await _repository.GetAllAsync(cancellationToken);

        return products.Adapt<List<ProductDto>>();
    }
}
