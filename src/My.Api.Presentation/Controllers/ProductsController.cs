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
    /// <summary>
    /// Creates a new product.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateProduct([FromBody] CreateProductCommand command)
    {
        var result = await Sender.Send(command);

        return result.Match(
            product => CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product),
            errors => Problem(errors));
    }

    /// <summary>
    /// Gets all products.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ProductDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetProducts()
    {
        var result = await Sender.Send(new GetProductsQuery());

        return result.Match(
            products => Ok(products),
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
        var result = await Sender.Send(new GetProductQuery(id));

        return result.Match(
            product => Ok(product),
            errors => Problem(errors));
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
        var command = new UpdateProductCommand(id, request.Name, request.Price, request.Description);
        var result = await Sender.Send(command);

        return result.Match(
            product => Ok(product),
            errors => Problem(errors));
    }

    /// <summary>
    /// Deletes a product.
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var result = await Sender.Send(new DeleteProductCommand(id));

        return result.Match(
            _ => NoContent(),
            errors => Problem(errors));
    }
}

/// <summary>
/// Request body for updating a product.
/// </summary>
public record UpdateProductRequest(string Name, decimal Price, string? Description);
