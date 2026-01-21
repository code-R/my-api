using My.Api.Application.Common.Interfaces;
using My.Api.Application.UseCases.Products.Queries.GetProduct;
using My.Api.Domain.Aggregates.Products;
using FluentAssertions;
using Moq;

namespace My.Api.Application.UnitTests.UseCases.Products;

/// <summary>
/// BDD-style tests for GetProductQueryHandler.
/// </summary>
public class GetProductQueryHandlerTests
{
    private readonly Mock<IProductRepository> _mockRepository;
    private readonly GetProductQueryHandler _handler;

    public GetProductQueryHandlerTests()
    {
        _mockRepository = new Mock<IProductRepository>();
        _handler = new GetProductQueryHandler(_mockRepository.Object);
    }

    #region Scenario 1: Product exists

    [Fact]
    public async Task Given_ProductExists_When_GetProductById_Then_ReturnProductDetails()
    {
        // Given: A product exists in the system
        var existingProduct = Product.Create("Widget Pro", 29.99m, "A professional widget");

        _mockRepository
            .Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingProduct);

        // When: I request that product by its identifier
        var query = new GetProductQuery(1);
        var result = await _handler.Handle(query, CancellationToken.None);

        // Then: I receive all the product's details
        result.IsSuccess.Should().BeTrue();
        result.Value.Name.Should().Be("Widget Pro");
        result.Value.Price.Should().Be(29.99m);
        result.Value.Description.Should().Be("A professional widget");
    }

    #endregion

    #region Scenario 2: Product does not exist

    [Fact]
    public async Task Given_ProductDoesNotExist_When_GetProductById_Then_ReturnNotFoundError()
    {
        // Given: I request a product that does not exist
        _mockRepository
            .Setup(x => x.GetByIdAsync(999, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product?)null);

        // When: The system processes my request
        var query = new GetProductQuery(999);
        var result = await _handler.Handle(query, CancellationToken.None);

        // Then: I receive a clear message indicating the product was not found
        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be("Product.NotFound");
        result.FirstError.Description.Should().Contain("999");
    }

    #endregion
}
