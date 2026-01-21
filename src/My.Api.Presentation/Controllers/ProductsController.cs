using My.Api.Application.UseCases.Products.Commands.CreateProduct;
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
}
