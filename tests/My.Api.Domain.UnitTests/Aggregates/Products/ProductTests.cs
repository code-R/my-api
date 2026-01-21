using FluentAssertions;
using My.Api.Domain.Aggregates.Products;

namespace My.Api.Domain.UnitTests.Aggregates.Products;

public class ProductTests
{
    #region Create Tests

    [Fact]
    public void Create_WithValidData_ShouldCreateProductWithCorrectValues()
    {
        // Arrange
        const string name = "Test Product";
        const decimal price = 29.99m;
        const string description = "A test product description";

        // Act
        var product = Product.Create(name, price, description);

        // Assert
        product.Name.Should().Be(name);
        product.Price.Should().Be(price);
        product.Description.Should().Be(description);
    }

    [Fact]
    public void Create_WithoutDescription_ShouldCreateProductWithNullDescription()
    {
        // Arrange
        const string name = "Test Product";
        const decimal price = 19.99m;

        // Act
        var product = Product.Create(name, price);

        // Assert
        product.Name.Should().Be(name);
        product.Price.Should().Be(price);
        product.Description.Should().BeNull();
    }

    [Fact]
    public void Create_WithZeroPrice_ShouldCreateProduct()
    {
        // Arrange
        const string name = "Free Product";
        const decimal price = 0m;

        // Act
        var product = Product.Create(name, price);

        // Assert
        product.Price.Should().Be(0m);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithInvalidName_ShouldThrowArgumentException(string? invalidName)
    {
        // Arrange
        const decimal price = 10.00m;

        // Act
        var act = () => Product.Create(invalidName!, price);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*name*");
    }

    [Fact]
    public void Create_WithNegativePrice_ShouldThrowArgumentException()
    {
        // Arrange
        const string name = "Test Product";
        const decimal negativePrice = -5.00m;

        // Act
        var act = () => Product.Create(name, negativePrice);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*price*");
    }

    #endregion

    #region UpdateName Tests

    [Fact]
    public void UpdateName_WithValidName_ShouldUpdateName()
    {
        // Arrange
        var product = Product.Create("Original Name", 10.00m);
        const string newName = "Updated Name";

        // Act
        product.UpdateName(newName);

        // Assert
        product.Name.Should().Be(newName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void UpdateName_WithInvalidName_ShouldThrowArgumentException(string? invalidName)
    {
        // Arrange
        var product = Product.Create("Original Name", 10.00m);

        // Act
        var act = () => product.UpdateName(invalidName!);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*name*");
    }

    #endregion

    #region UpdatePrice Tests

    [Fact]
    public void UpdatePrice_WithValidPrice_ShouldUpdatePrice()
    {
        // Arrange
        var product = Product.Create("Test Product", 10.00m);
        const decimal newPrice = 25.99m;

        // Act
        product.UpdatePrice(newPrice);

        // Assert
        product.Price.Should().Be(newPrice);
    }

    [Fact]
    public void UpdatePrice_WithZeroPrice_ShouldUpdatePrice()
    {
        // Arrange
        var product = Product.Create("Test Product", 10.00m);

        // Act
        product.UpdatePrice(0m);

        // Assert
        product.Price.Should().Be(0m);
    }

    [Fact]
    public void UpdatePrice_WithNegativePrice_ShouldThrowArgumentException()
    {
        // Arrange
        var product = Product.Create("Test Product", 10.00m);

        // Act
        var act = () => product.UpdatePrice(-5.00m);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*price*");
    }

    #endregion

    #region UpdateDescription Tests

    [Fact]
    public void UpdateDescription_WithValidDescription_ShouldUpdateDescription()
    {
        // Arrange
        var product = Product.Create("Test Product", 10.00m, "Original description");
        const string newDescription = "Updated description";

        // Act
        product.UpdateDescription(newDescription);

        // Assert
        product.Description.Should().Be(newDescription);
    }

    [Fact]
    public void UpdateDescription_WithNull_ShouldSetDescriptionToNull()
    {
        // Arrange
        var product = Product.Create("Test Product", 10.00m, "Original description");

        // Act
        product.UpdateDescription(null);

        // Assert
        product.Description.Should().BeNull();
    }

    #endregion
}
