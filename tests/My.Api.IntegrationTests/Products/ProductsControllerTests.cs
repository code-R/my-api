using System.Net;
using System.Net.Http.Json;
using My.Api.Application.UseCases.Products.Commands.CreateProduct;
using My.Api.Application.UseCases.Products.Queries.GetProduct;
using My.Api.IntegrationTests.Fixtures;
using My.Api.Presentation.Controllers;
using FluentAssertions;

namespace My.Api.IntegrationTests.Products;

public class ProductsControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public ProductsControllerTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    #region POST /api/products

    [Fact]
    public async Task CreateProduct_WithValidData_ShouldReturn201()
    {
        // Arrange
        var command = new CreateProductCommand("Integration Test Widget", 29.99m, "A test widget");

        // Act
        var response = await _client.PostAsJsonAsync("/api/products", command);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        response.Headers.Location.Should().NotBeNull();

        var product = await response.Content.ReadFromJsonAsync<ProductDto>();
        product.Should().NotBeNull();
        product!.Name.Should().Be("Integration Test Widget");
        product.Price.Should().Be(29.99m);
        product.Description.Should().Be("A test widget");
    }

    [Fact]
    public async Task CreateProduct_WithInvalidData_ShouldReturn400()
    {
        // Arrange
        var command = new CreateProductCommand("", -10m, null);

        // Act
        var response = await _client.PostAsJsonAsync("/api/products", command);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    #endregion

    #region GET /api/products/{id}

    [Fact]
    public async Task GetProduct_WhenNotExists_ShouldReturn404()
    {
        // Act
        var response = await _client.GetAsync("/api/products/999999");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CreateAndGetProduct_ShouldReturnCreatedProduct()
    {
        // Arrange - Create a product
        var command = new CreateProductCommand("Get Test Widget", 19.99m, "Test description");
        var createResponse = await _client.PostAsJsonAsync("/api/products", command);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var createdProduct = await createResponse.Content.ReadFromJsonAsync<ProductDto>();

        // Act - Get the product
        var getResponse = await _client.GetAsync($"/api/products/{createdProduct!.Id}");

        // Assert
        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var retrievedProduct = await getResponse.Content.ReadFromJsonAsync<ProductDto>();
        retrievedProduct.Should().NotBeNull();
        retrievedProduct!.Id.Should().Be(createdProduct.Id);
        retrievedProduct.Name.Should().Be("Get Test Widget");
    }

    #endregion

    #region GET /api/products

    [Fact]
    public async Task GetProducts_ShouldReturnListOfProducts()
    {
        // Arrange - Create products
        await _client.PostAsJsonAsync("/api/products", new CreateProductCommand("List Widget A", 10.00m, null));
        await _client.PostAsJsonAsync("/api/products", new CreateProductCommand("List Widget B", 20.00m, null));

        // Act
        var response = await _client.GetAsync("/api/products");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var products = await response.Content.ReadFromJsonAsync<List<ProductDto>>();
        products.Should().NotBeNull();
        products!.Count.Should().BeGreaterThanOrEqualTo(2);
    }

    #endregion

    #region PUT /api/products/{id}

    [Fact]
    public async Task UpdateProduct_WithValidData_ShouldReturn200()
    {
        // Arrange - Create a product first
        var createCommand = new CreateProductCommand("Original Widget", 15.00m, "Original description");
        var createResponse = await _client.PostAsJsonAsync("/api/products", createCommand);
        var createdProduct = await createResponse.Content.ReadFromJsonAsync<ProductDto>();

        // Act - Update the product
        var updateRequest = new UpdateProductRequest("Updated Widget", 25.00m, "Updated description");
        var updateResponse = await _client.PutAsJsonAsync($"/api/products/{createdProduct!.Id}", updateRequest);

        // Assert
        updateResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var updatedProduct = await updateResponse.Content.ReadFromJsonAsync<ProductDto>();
        updatedProduct.Should().NotBeNull();
        updatedProduct!.Name.Should().Be("Updated Widget");
        updatedProduct.Price.Should().Be(25.00m);
        updatedProduct.Description.Should().Be("Updated description");
    }

    [Fact]
    public async Task UpdateProduct_WhenNotExists_ShouldReturn404()
    {
        // Arrange
        var updateRequest = new UpdateProductRequest("Some Widget", 10.00m, null);

        // Act
        var response = await _client.PutAsJsonAsync("/api/products/999999", updateRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    #endregion

    #region DELETE /api/products/{id}

    [Fact]
    public async Task DeleteProduct_WhenExists_ShouldReturn204()
    {
        // Arrange - Create a product first
        var createCommand = new CreateProductCommand("Delete Me Widget", 5.00m, null);
        var createResponse = await _client.PostAsJsonAsync("/api/products", createCommand);
        var createdProduct = await createResponse.Content.ReadFromJsonAsync<ProductDto>();

        // Act - Delete the product
        var deleteResponse = await _client.DeleteAsync($"/api/products/{createdProduct!.Id}");

        // Assert
        deleteResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

        // Verify product is actually deleted
        var getResponse = await _client.GetAsync($"/api/products/{createdProduct.Id}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task DeleteProduct_WhenNotExists_ShouldReturn404()
    {
        // Act
        var response = await _client.DeleteAsync("/api/products/999999");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    #endregion

    #region Full CRUD Workflow

    [Fact]
    public async Task FullCrudWorkflow_ShouldSucceed()
    {
        // 1. Create
        var createCommand = new CreateProductCommand("CRUD Workflow Widget", 50.00m, "Testing full CRUD");
        var createResponse = await _client.PostAsJsonAsync("/api/products", createCommand);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var created = await createResponse.Content.ReadFromJsonAsync<ProductDto>();

        // 2. Read
        var getResponse = await _client.GetAsync($"/api/products/{created!.Id}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var retrieved = await getResponse.Content.ReadFromJsonAsync<ProductDto>();
        retrieved!.Name.Should().Be("CRUD Workflow Widget");

        // 3. Update
        var updateRequest = new UpdateProductRequest("CRUD Workflow Widget v2", 75.00m, "Updated description");
        var updateResponse = await _client.PutAsJsonAsync($"/api/products/{created.Id}", updateRequest);
        updateResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var updated = await updateResponse.Content.ReadFromJsonAsync<ProductDto>();
        updated!.Name.Should().Be("CRUD Workflow Widget v2");
        updated.Price.Should().Be(75.00m);

        // 4. Delete
        var deleteResponse = await _client.DeleteAsync($"/api/products/{created.Id}");
        deleteResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

        // 5. Verify deleted
        var verifyResponse = await _client.GetAsync($"/api/products/{created.Id}");
        verifyResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    #endregion
}
