using My.Api.Application.UseCases.Clients.Commands.CreateClient;
using FluentAssertions;

namespace My.Api.Application.UnitTests.UseCases.Clients;

public class CreateClientCommandValidatorTests
{
    private readonly CreateClientCommandValidator _validator = new();

    [Fact]
    public void Validate_WithValidCommand_ShouldPass()
    {
        // Arrange
        var command = new CreateClientCommand("Test Client", "test-client", "A description");

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public void Validate_WithEmptyName_ShouldFail(string? name)
    {
        // Arrange
        var command = new CreateClientCommand(name!, "test-client");

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Name");
    }

    [Fact]
    public void Validate_WithNameExceeding100Chars_ShouldFail()
    {
        // Arrange
        var longName = new string('a', 101);
        var command = new CreateClientCommand(longName, "test-client");

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Name" && e.ErrorMessage.Contains("100"));
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public void Validate_WithEmptyIdentifier_ShouldFail(string? identifier)
    {
        // Arrange
        var command = new CreateClientCommand("Test Client", identifier!);

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "ClientIdentifier");
    }

    [Theory]
    [InlineData("test client")]
    [InlineData("test@client")]
    [InlineData("test.client")]
    public void Validate_WithInvalidIdentifierFormat_ShouldFail(string identifier)
    {
        // Arrange
        var command = new CreateClientCommand("Test Client", identifier);

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "ClientIdentifier");
    }

    [Theory]
    [InlineData("test-client")]
    [InlineData("test_client")]
    [InlineData("TestClient123")]
    public void Validate_WithValidIdentifierFormat_ShouldPass(string identifier)
    {
        // Arrange
        var command = new CreateClientCommand("Test Client", identifier);

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_WithDescriptionExceeding500Chars_ShouldFail()
    {
        // Arrange
        var longDescription = new string('a', 501);
        var command = new CreateClientCommand("Test Client", "test-client", longDescription);

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Description" && e.ErrorMessage.Contains("500"));
    }
}
