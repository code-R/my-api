using My.Api.Application.Common.Interfaces;
using My.Api.Application.UseCases.Products.Queries.GetProduct;
using My.Api.Domain.Aggregates.Products;
using My.Api.Domain.Common.Errors;
using Mapster;
using MediatR;

namespace My.Api.Application.UseCases.Products.Commands.UpdateProduct;

/// <summary>
/// Handler for UpdateProductCommand.
/// </summary>
public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, ErrorOr<ProductDto>>
{
    private readonly IProductRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateProductCommandHandler(IProductRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<ProductDto>> Handle(UpdateProductCommand command, CancellationToken cancellationToken)
    {
        var product = await _repository.GetByIdAsync(command.Id, cancellationToken);

        if (product is null)
        {
            return ProductErrors.NotFound(command.Id);
        }

        // Update product properties
        product.UpdateName(command.Name);
        product.UpdatePrice(command.Price);
        product.UpdateDescription(command.Description);

        await _repository.UpdateAsync(product, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return product.Adapt<ProductDto>();
    }
}
