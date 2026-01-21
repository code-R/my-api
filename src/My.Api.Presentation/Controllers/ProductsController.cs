using My.Api.Application.UseCases.Products.Commands.CreateProduct;
using My.Api.Application.UseCases.Products.Commands.DeleteProduct;
using My.Api.Application.UseCases.Products.Commands.UpdateProduct;
using My.Api.Application.UseCases.Products.Queries.GetProduct;
using My.Api.Application.UseCases.Products.Queries.GetProducts;
using Microsoft.AspNetCore.Mvc;

namespace My.Api.Presentation.Controllers;

/// <summary>
/// Controller for managing products.
/// </summary>
[Route("api/[controller]")]
public class ProductsController : ApiControllerBase
{
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(ILogger<ProductsController> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Creates a new product.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateProduct([FromBody] CreateProductCommand command)
    {
        _logger.LogInformation("Creating product with name: {ProductName}", command.Name);

        var result = await Sender.Send(command);

        return result.Match(
            product =>
            {
                _logger.LogInformation("Product created with ID: {ProductId}", product.Id);
                return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
            },
            errors =>
            {
                _logger.LogWarning("Failed to create product: {Errors}", string.Join(", ", errors.Select(e => e.Code)));
                return Problem(errors);
            });
    }

    /// <summary>
    /// Gets all products.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ProductDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetProducts()
    {
        _logger.LogInformation("Retrieving all products");

        var result = await Sender.Send(new GetProductsQuery());

        return result.Match(
            products =>
            {
                _logger.LogInformation("Retrieved {ProductCount} products", products.Count);
                return Ok(products);
            },
            errors => Problem(errors));
    }

    /// <summary>
    /// Gets a product by ID.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProduct(int id)
    {
        _logger.LogInformation("Retrieving product with ID: {ProductId}", id);

        var result = await Sender.Send(new GetProductQuery(id));

        return result.Match(
            product =>
            {
                _logger.LogInformation("Retrieved product: {ProductName}", product.Name);
                return Ok(product);
            },
            errors =>
            {
                _logger.LogWarning("Product not found with ID: {ProductId}", id);
                return Problem(errors);
            });
    }

    /// <summary>
    /// Updates an existing product.
    /// </summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateProduct(int id, [FromBody] UpdateProductRequest request)
    {
        _logger.LogInformation("Updating product with ID: {ProductId}", id);

        var command = new UpdateProductCommand(id, request.Name, request.Price, request.Description);
        var result = await Sender.Send(command);

        return result.Match(
            product =>
            {
                _logger.LogInformation("Product updated: {ProductId}", product.Id);
                return Ok(product);
            },
            errors =>
            {
                _logger.LogWarning("Failed to update product {ProductId}: {Errors}", id, string.Join(", ", errors.Select(e => e.Code)));
                return Problem(errors);
            });
    }

    /// <summary>
    /// Deletes a product.
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        _logger.LogInformation("Deleting product with ID: {ProductId}", id);

        var result = await Sender.Send(new DeleteProductCommand(id));

        return result.Match(
            _ =>
            {
                _logger.LogInformation("Product deleted: {ProductId}", id);
                return NoContent();
            },
            errors =>
            {
                _logger.LogWarning("Failed to delete product {ProductId}: {Errors}", id, string.Join(", ", errors.Select(e => e.Code)));
                return Problem(errors);
            });
    }
}

/// <summary>
/// Request body for updating a product.
/// </summary>
public record UpdateProductRequest(string Name, decimal Price, string? Description);
