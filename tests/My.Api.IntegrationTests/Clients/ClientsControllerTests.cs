using System.Net;
using System.Net.Http.Json;
using My.Api.Application.UseCases.Clients.Commands.CreateClient;
using My.Api.Application.UseCases.Clients.Queries.GetClient;
using My.Api.IntegrationTests.Fixtures;
using FluentAssertions;

namespace My.Api.IntegrationTests.Clients;

public class ClientsControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public ClientsControllerTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task CreateClient_WithValidData_ShouldReturn201()
    {
        // Arrange
        var command = new CreateClientCommand("Integration Test Client", "int-test-client", "Test description");

        // Act
        var response = await _client.PostAsJsonAsync("/api/clients", command);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var client = await response.Content.ReadFromJsonAsync<ClientDto>();
        client.Should().NotBeNull();
        client!.Name.Should().Be("Integration Test Client");
        client.ClientIdentifier.Should().Be("int-test-client");
    }

    [Fact]
    public async Task CreateClient_WithInvalidData_ShouldReturn400()
    {
        // Arrange
        var command = new CreateClientCommand("", "");

        // Act
        var response = await _client.PostAsJsonAsync("/api/clients", command);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetClient_WhenNotExists_ShouldReturn404()
    {
        // Act
        var response = await _client.GetAsync("/api/clients/999999");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CreateAndGetClient_ShouldReturnCreatedClient()
    {
        // Arrange
        var command = new CreateClientCommand("Get Test Client", "get-test-client");

        // Create
        var createResponse = await _client.PostAsJsonAsync("/api/clients", command);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var createdClient = await createResponse.Content.ReadFromJsonAsync<ClientDto>();

        // Get
        var getResponse = await _client.GetAsync($"/api/clients/{createdClient!.Id}");

        // Assert
        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var retrievedClient = await getResponse.Content.ReadFromJsonAsync<ClientDto>();
        retrievedClient.Should().NotBeNull();
        retrievedClient!.Id.Should().Be(createdClient.Id);
        retrievedClient.Name.Should().Be("Get Test Client");
    }

    [Fact]
    public async Task HealthEndpoint_ShouldReturn200()
    {
        // Act
        var response = await _client.GetAsync("/api/health/ping");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
