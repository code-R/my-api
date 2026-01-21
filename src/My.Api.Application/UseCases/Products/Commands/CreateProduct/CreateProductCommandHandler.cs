using My.Api.Application.Common.Interfaces;
using My.Api.Application.UseCases.Products.Queries.GetProduct;
using My.Api.Domain.Aggregates.Products;
using My.Api.Domain.Common.Errors;
using Mapster;
using MediatR;

namespace My.Api.Application.UseCases.Products.Commands.CreateProduct;

/// <summary>
/// Handler for CreateProductCommand.
/// </summary>
public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, ErrorOr<ProductDto>>
{
    private readonly IProductRepository _repository;

    public CreateProductCommandHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<ErrorOr<ProductDto>> Handle(CreateProductCommand command, CancellationToken cancellationToken)
    {
        // Check for duplicate name
        if (await _repository.ExistsByNameAsync(command.Name, cancellationToken))
        {
            return ProductErrors.DuplicateName(command.Name);
        }

        // Create the product
        var product = Product.Create(command.Name, command.Price, command.Description);

        await _repository.AddAsync(product, cancellationToken);

        return product.Adapt<ProductDto>();
    }
}
