using My.Api.Application.UseCases.Clients.Commands.CreateClient;
using My.Api.Application.UseCases.Clients.Queries.GetClient;
using Microsoft.AspNetCore.Mvc;

namespace My.Api.Presentation.Controllers;

/// <summary>
/// Controller for managing clients.
/// </summary>
[Route("api/[controller]")]
public class ClientsController : ApiControllerBase
{
    /// <summary>
    /// Gets a client by ID.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ClientDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetClient(int id)
    {
        var result = await Sender.Send(new GetClientQuery(id));

        return result.Match(
            client => Ok(client),
            errors => Problem(errors));
    }

    /// <summary>
    /// Creates a new client.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ClientDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateClient([FromBody] CreateClientCommand command)
    {
        var result = await Sender.Send(command);

        return result.Match(
            client => CreatedAtAction(nameof(GetClient), new { id = client.Id }, client),
            errors => Problem(errors));
    }
}
