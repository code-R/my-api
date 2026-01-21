using My.Api.Application.Common.Interfaces;
using My.Api.Domain.Aggregates.Products;
using My.Api.Domain.Common.Errors;
using Mapster;
using MediatR;

namespace My.Api.Application.UseCases.Products.Queries.GetProduct;

/// <summary>
/// Handler for GetProductQuery.
/// </summary>
public class GetProductQueryHandler : IRequestHandler<GetProductQuery, ErrorOr<ProductDto>>
{
    private readonly IProductRepository _repository;

    public GetProductQueryHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<ErrorOr<ProductDto>> Handle(GetProductQuery query, CancellationToken cancellationToken)
    {
        var product = await _repository.GetByIdAsync(query.Id, cancellationToken);

        if (product is null)
        {
            return ProductErrors.NotFound(query.Id);
        }

        return product.Adapt<ProductDto>();
    }
}
