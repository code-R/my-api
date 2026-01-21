using My.Api.Application.UseCases.Clients.Queries.GetClient;
using My.Api.Domain.Aggregates.Clients;
using Mapster;

namespace My.Api.Application.Common.Mappings;

/// <summary>
/// Configures Mapster mappings for the application.
/// </summary>
public static class MappingConfig
{
    public static void Configure()
    {
        // Client mappings
        TypeAdapterConfig<Client, ClientDto>.NewConfig()
            .Map(dest => dest.Id, src => src.Id)
            .Map(dest => dest.Name, src => src.Name)
            .Map(dest => dest.Description, src => src.Description)
            .Map(dest => dest.ClientIdentifier, src => src.ClientIdentifier)
            .Map(dest => dest.IsActive, src => src.IsActive);
    }
}
