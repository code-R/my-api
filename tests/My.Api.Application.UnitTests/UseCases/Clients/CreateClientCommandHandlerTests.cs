using My.Api.Application.Common.Interfaces;
using My.Api.Application.UseCases.Clients.Commands.CreateClient;
using My.Api.Domain.Aggregates.Clients;
using FluentAssertions;
using Moq;

namespace My.Api.Application.UnitTests.UseCases.Clients;

public class CreateClientCommandHandlerTests
{
    private readonly Mock<IClientRepository> _mockRepository;
    private readonly Mock<IUnitOfWork> _mockUnitOfWork;
    private readonly CreateClientCommandHandler _handler;

    public CreateClientCommandHandlerTests()
    {
        _mockRepository = new Mock<IClientRepository>();
        _mockUnitOfWork = new Mock<IUnitOfWork>();
        _handler = new CreateClientCommandHandler(_mockRepository.Object, _mockUnitOfWork.Object);
    }

    [Fact]
    public async Task Handle_WhenClientDoesNotExist_ShouldCreateClient()
    {
        // Arrange
        var command = new CreateClientCommand("Test Client", "test-client", "A test client");
        _mockRepository.Setup(x => x.ExistsByNameAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _mockRepository.Setup(x => x.ExistsByIdentifierAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Name.Should().Be("Test Client");
        result.Value.ClientIdentifier.Should().Be("test-client");
        result.Value.Description.Should().Be("A test client");

        _mockRepository.Verify(x => x.AddAsync(It.IsAny<Client>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenNameAlreadyExists_ShouldReturnDuplicateNameError()
    {
        // Arrange
        var command = new CreateClientCommand("Existing Client", "new-client");
        _mockRepository.Setup(x => x.ExistsByNameAsync("Existing Client", It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be("Client.DuplicateName");

        _mockRepository.Verify(x => x.AddAsync(It.IsAny<Client>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WhenIdentifierAlreadyExists_ShouldReturnDuplicateIdentifierError()
    {
        // Arrange
        var command = new CreateClientCommand("New Client", "existing-identifier");
        _mockRepository.Setup(x => x.ExistsByNameAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _mockRepository.Setup(x => x.ExistsByIdentifierAsync("existing-identifier", It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be("Client.DuplicateIdentifier");

        _mockRepository.Verify(x => x.AddAsync(It.IsAny<Client>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
