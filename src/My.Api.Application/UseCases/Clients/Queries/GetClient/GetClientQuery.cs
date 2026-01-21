using My.Api.Domain.Common.Errors;
using MediatR;

namespace My.Api.Application.UseCases.Clients.Queries.GetClient;

/// <summary>
/// Query to retrieve a client by ID.
/// </summary>
public record GetClientQuery(int Id) : IRequest<ErrorOr<ClientDto>>;
