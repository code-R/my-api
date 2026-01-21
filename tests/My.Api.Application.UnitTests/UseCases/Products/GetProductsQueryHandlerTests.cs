using My.Api.Application.Common.Interfaces;
using My.Api.Application.UseCases.Products.Queries.GetProducts;
using My.Api.Domain.Aggregates.Products;
using FluentAssertions;
using Moq;

namespace My.Api.Application.UnitTests.UseCases.Products;

/// <summary>
/// BDD-style tests for GetProductsQueryHandler.
/// </summary>
public class GetProductsQueryHandlerTests
{
    private readonly Mock<IProductRepository> _mockRepository;
    private readonly GetProductsQueryHandler _handler;

    public GetProductsQueryHandlerTests()
    {
        _mockRepository = new Mock<IProductRepository>();
        _handler = new GetProductsQueryHandler(_mockRepository.Object);
    }

    #region Scenario 1: Multiple products exist

    [Fact]
    public async Task Given_MultipleProductsExist_When_ListProducts_Then_ReturnAllProducts()
    {
        // Given: Multiple products exist in the system
        var products = new List<Product>
        {
            Product.Create("Widget A", 19.99m, "First widget"),
            Product.Create("Widget B", 29.99m, "Second widget"),
            Product.Create("Widget C", 39.99m, "Third widget")
        };

        _mockRepository
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(products);

        // When: I request the list of all products
        var query = new GetProductsQuery();
        var result = await _handler.Handle(query, CancellationToken.None);

        // Then: I receive a collection containing all products
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().HaveCount(3);
        result.Value.Select(p => p.Name).Should().Contain(new[] { "Widget A", "Widget B", "Widget C" });
    }

    #endregion

    #region Scenario 2: No products exist

    [Fact]
    public async Task Given_NoProductsExist_When_ListProducts_Then_ReturnEmptyCollection()
    {
        // Given: No products exist in the system
        _mockRepository
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Product>());

        // When: I request the list of all products
        var query = new GetProductsQuery();
        var result = await _handler.Handle(query, CancellationToken.None);

        // Then: I receive an empty collection (not an error)
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeEmpty();
    }

    #endregion
}
