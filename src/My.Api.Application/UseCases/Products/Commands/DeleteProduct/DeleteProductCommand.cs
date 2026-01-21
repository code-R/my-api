using My.Api.Domain.Common.Errors;
using MediatR;

namespace My.Api.Application.UseCases.Products.Commands.DeleteProduct;

/// <summary>
/// Command to delete a product.
/// </summary>
public record DeleteProductCommand(int Id) : IRequest<ErrorOr<bool>>;
