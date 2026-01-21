using My.Api.Application.Common.Interfaces;
using My.Api.Application.UseCases.Products.Commands.DeleteProduct;
using My.Api.Domain.Aggregates.Products;
using FluentAssertions;
using Moq;

namespace My.Api.Application.UnitTests.UseCases.Products;

/// <summary>
/// BDD-style tests for DeleteProductCommandHandler.
/// </summary>
public class DeleteProductCommandHandlerTests
{
    private readonly Mock<IProductRepository> _mockRepository;
    private readonly Mock<IUnitOfWork> _mockUnitOfWork;
    private readonly DeleteProductCommandHandler _handler;

    public DeleteProductCommandHandlerTests()
    {
        _mockRepository = new Mock<IProductRepository>();
        _mockUnitOfWork = new Mock<IUnitOfWork>();
        _handler = new DeleteProductCommandHandler(_mockRepository.Object, _mockUnitOfWork.Object);
    }

    #region Scenario 1: Product exists, successful delete

    [Fact]
    public async Task Given_ProductExists_When_Delete_Then_ProductRemovedSuccessfully()
    {
        // Given: A product exists in the system
        var existingProduct = Product.Create("Widget to Delete", 19.99m, "Soon to be deleted");

        _mockRepository
            .Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingProduct);

        // When: I request to delete that product
        var command = new DeleteProductCommand(1);
        var result = await _handler.Handle(command, CancellationToken.None);

        // Then: The product is removed and I receive confirmation
        result.IsSuccess.Should().BeTrue();

        _mockRepository.Verify(
            x => x.DeleteAsync(existingProduct, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    #endregion

    #region Scenario 2: Product does not exist

    [Fact]
    public async Task Given_ProductDoesNotExist_When_Delete_Then_ReturnNotFoundError()
    {
        // Given: I attempt to delete a product that does not exist
        _mockRepository
            .Setup(x => x.GetByIdAsync(999, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product?)null);

        // When: The system processes my request
        var command = new DeleteProductCommand(999);
        var result = await _handler.Handle(command, CancellationToken.None);

        // Then: I receive a clear message indicating the product was not found
        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be("Product.NotFound");
        result.FirstError.Description.Should().Contain("999");

        _mockRepository.Verify(
            x => x.DeleteAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    #endregion
}
