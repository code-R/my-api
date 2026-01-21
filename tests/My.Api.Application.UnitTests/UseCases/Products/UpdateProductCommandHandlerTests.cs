using My.Api.Application.Common.Interfaces;
using My.Api.Application.UseCases.Products.Commands.UpdateProduct;
using My.Api.Domain.Aggregates.Products;
using FluentAssertions;
using Moq;

namespace My.Api.Application.UnitTests.UseCases.Products;

/// <summary>
/// BDD-style tests for UpdateProductCommandHandler.
/// </summary>
public class UpdateProductCommandHandlerTests
{
    private readonly Mock<IProductRepository> _mockRepository;
    private readonly Mock<IUnitOfWork> _mockUnitOfWork;
    private readonly UpdateProductCommandHandler _handler;

    public UpdateProductCommandHandlerTests()
    {
        _mockRepository = new Mock<IProductRepository>();
        _mockUnitOfWork = new Mock<IUnitOfWork>();
        _handler = new UpdateProductCommandHandler(_mockRepository.Object, _mockUnitOfWork.Object);
    }

    #region Scenario 1: Product exists, valid update

    [Fact]
    public async Task Given_ProductExists_When_UpdateWithValidInfo_Then_ProductUpdatedSuccessfully()
    {
        // Given: A product exists in the system
        var existingProduct = Product.Create("Original Widget", 19.99m, "Original description");

        _mockRepository
            .Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingProduct);

        // When: I submit updated information for that product
        var command = new UpdateProductCommand(
            Id: 1,
            Name: "Updated Widget",
            Price: 29.99m,
            Description: "Updated description");

        var result = await _handler.Handle(command, CancellationToken.None);

        // Then: The product is updated and I receive confirmation
        result.IsSuccess.Should().BeTrue();
        result.Value.Name.Should().Be("Updated Widget");
        result.Value.Price.Should().Be(29.99m);
        result.Value.Description.Should().Be("Updated description");

        _mockRepository.Verify(
            x => x.UpdateAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    #endregion

    #region Scenario 2: Product does not exist

    [Fact]
    public async Task Given_ProductDoesNotExist_When_Update_Then_ReturnNotFoundError()
    {
        // Given: I attempt to update a product that does not exist
        _mockRepository
            .Setup(x => x.GetByIdAsync(999, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product?)null);

        // When: The system processes my request
        var command = new UpdateProductCommand(
            Id: 999,
            Name: "Some Widget",
            Price: 10.00m,
            Description: null);

        var result = await _handler.Handle(command, CancellationToken.None);

        // Then: I receive a clear message indicating the product was not found
        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be("Product.NotFound");
        result.FirstError.Description.Should().Contain("999");

        _mockRepository.Verify(
            x => x.UpdateAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    #endregion

    #region Scenario 3: Invalid data (validation handled by validator, but verify handler behavior)

    // Note: Validation errors (empty name, negative price) are handled by
    // UpdateProductCommandValidator via MediatR pipeline before reaching handler

    #endregion
}
