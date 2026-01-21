using My.Api.Application.Common.Interfaces;
using My.Api.Application.UseCases.Clients.Queries.GetClient;
using My.Api.Domain.Aggregates.Clients;
using My.Api.Domain.Common.Errors;
using Mapster;
using MediatR;

namespace My.Api.Application.UseCases.Clients.Commands.CreateClient;

/// <summary>
/// Handler for CreateClientCommand.
/// </summary>
public class CreateClientCommandHandler : IRequestHandler<CreateClientCommand, ErrorOr<ClientDto>>
{
    private readonly IClientRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateClientCommandHandler(IClientRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<ClientDto>> Handle(CreateClientCommand command, CancellationToken cancellationToken)
    {
        // Check for duplicate name
        if (await _repository.ExistsByNameAsync(command.Name, cancellationToken))
        {
            return ClientErrors.DuplicateName(command.Name);
        }

        // Check for duplicate identifier
        if (await _repository.ExistsByIdentifierAsync(command.ClientIdentifier, cancellationToken))
        {
            return ClientErrors.DuplicateIdentifier(command.ClientIdentifier);
        }

        // Create the client
        var client = Client.Create(command.Name, command.ClientIdentifier, command.Description);

        await _repository.AddAsync(client, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return client.Adapt<ClientDto>();
    }
}
