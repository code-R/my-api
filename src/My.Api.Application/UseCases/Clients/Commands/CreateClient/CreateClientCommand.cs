using My.Api.Application.UseCases.Clients.Queries.GetClient;
using My.Api.Domain.Common.Errors;
using MediatR;

namespace My.Api.Application.UseCases.Clients.Commands.CreateClient;

/// <summary>
/// Command to create a new client.
/// </summary>
public record CreateClientCommand(
    string Name,
    string ClientIdentifier,
    string? Description = null) : IRequest<ErrorOr<ClientDto>>;
