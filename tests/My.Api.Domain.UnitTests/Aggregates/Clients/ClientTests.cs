using My.Api.Domain.Aggregates.Clients;
using FluentAssertions;

namespace My.Api.Domain.UnitTests.Aggregates.Clients;

public class ClientTests
{
    [Fact]
    public void Create_ShouldCreateClientWithCorrectValues()
    {
        // Arrange
        const string name = "Test Client";
        const string identifier = "test-client";
        const string description = "A test client";

        // Act
        var client = Client.Create(name, identifier, description);

        // Assert
        client.Name.Should().Be(name);
        client.ClientIdentifier.Should().Be(identifier);
        client.Description.Should().Be(description);
        client.IsActive.Should().BeTrue();
    }

    [Fact]
    public void Create_WithoutDescription_ShouldCreateClientWithNullDescription()
    {
        // Arrange
        const string name = "Test Client";
        const string identifier = "test-client";

        // Act
        var client = Client.Create(name, identifier);

        // Assert
        client.Name.Should().Be(name);
        client.ClientIdentifier.Should().Be(identifier);
        client.Description.Should().BeNull();
        client.IsActive.Should().BeTrue();
    }

    [Fact]
    public void UpdateName_ShouldUpdateName()
    {
        // Arrange
        var client = Client.Create("Original Name", "test-client");
        const string newName = "New Name";

        // Act
        client.UpdateName(newName);

        // Assert
        client.Name.Should().Be(newName);
    }

    [Fact]
    public void UpdateDescription_ShouldUpdateDescription()
    {
        // Arrange
        var client = Client.Create("Test Client", "test-client", "Original description");
        const string newDescription = "New description";

        // Act
        client.UpdateDescription(newDescription);

        // Assert
        client.Description.Should().Be(newDescription);
    }

    [Fact]
    public void Deactivate_ShouldSetIsActiveToFalse()
    {
        // Arrange
        var client = Client.Create("Test Client", "test-client");

        // Act
        client.Deactivate();

        // Assert
        client.IsActive.Should().BeFalse();
    }

    [Fact]
    public void Activate_ShouldSetIsActiveToTrue()
    {
        // Arrange
        var client = Client.Create("Test Client", "test-client");
        client.Deactivate();

        // Act
        client.Activate();

        // Assert
        client.IsActive.Should().BeTrue();
    }
}
