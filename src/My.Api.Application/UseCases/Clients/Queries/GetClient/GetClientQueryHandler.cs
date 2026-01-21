using My.Api.Application.Common.Interfaces;
using My.Api.Domain.Aggregates.Clients;
using My.Api.Domain.Common.Errors;
using Mapster;
using MediatR;

namespace My.Api.Application.UseCases.Clients.Queries.GetClient;

/// <summary>
/// Handler for GetClientQuery.
/// </summary>
public class GetClientQueryHandler : IRequestHandler<GetClientQuery, ErrorOr<ClientDto>>
{
    private readonly IClientRepository _repository;

    public GetClientQueryHandler(IClientRepository repository)
    {
        _repository = repository;
    }

    public async Task<ErrorOr<ClientDto>> Handle(GetClientQuery query, CancellationToken cancellationToken)
    {
        var client = await _repository.GetByIdAsync(query.Id, cancellationToken);

        if (client is null)
        {
            return ClientErrors.NotFound(query.Id);
        }

        return client.Adapt<ClientDto>();
    }
}
