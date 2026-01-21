using My.Api.Application.Common.Interfaces;
using My.Api.Domain.Aggregates.Products;
using My.Api.Domain.Common.Errors;
using MediatR;

namespace My.Api.Application.UseCases.Products.Commands.DeleteProduct;

/// <summary>
/// Handler for DeleteProductCommand.
/// </summary>
public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, ErrorOr<bool>>
{
    private readonly IProductRepository _repository;

    public DeleteProductCommandHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<ErrorOr<bool>> Handle(DeleteProductCommand command, CancellationToken cancellationToken)
    {
        var product = await _repository.GetByIdAsync(command.Id, cancellationToken);

        if (product is null)
        {
            return ProductErrors.NotFound(command.Id);
        }

        await _repository.DeleteAsync(product, cancellationToken);

        return true;
    }
}
