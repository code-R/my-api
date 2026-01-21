using My.Api.Domain.Common.Errors;
using FluentAssertions;

namespace My.Api.Domain.UnitTests.Common;

public class ErrorOrTests
{
    [Fact]
    public void ImplicitConversion_FromValue_ShouldCreateSuccessResult()
    {
        // Arrange
        const string value = "test value";

        // Act
        ErrorOr<string> result = value;

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.IsError.Should().BeFalse();
        result.Value.Should().Be(value);
    }

    [Fact]
    public void ImplicitConversion_FromError_ShouldCreateErrorResult()
    {
        // Arrange
        var error = Error.NotFound("Test.NotFound", "Test not found");

        // Act
        ErrorOr<string> result = error;

        // Assert
        result.IsError.Should().BeTrue();
        result.IsSuccess.Should().BeFalse();
        result.FirstError.Should().Be(error);
    }

    [Fact]
    public void Match_WhenSuccess_ShouldInvokeOnSuccess()
    {
        // Arrange
        ErrorOr<string> result = "success";
        var onSuccessCalled = false;
        var onErrorCalled = false;

        // Act
        var output = result.Match(
            value =>
            {
                onSuccessCalled = true;
                return value.ToUpper();
            },
            errors =>
            {
                onErrorCalled = true;
                return "error";
            });

        // Assert
        onSuccessCalled.Should().BeTrue();
        onErrorCalled.Should().BeFalse();
        output.Should().Be("SUCCESS");
    }

    [Fact]
    public void Match_WhenError_ShouldInvokeOnError()
    {
        // Arrange
        ErrorOr<string> result = Error.NotFound("Test.NotFound", "Not found");
        var onSuccessCalled = false;
        var onErrorCalled = false;

        // Act
        var output = result.Match(
            value =>
            {
                onSuccessCalled = true;
                return value;
            },
            errors =>
            {
                onErrorCalled = true;
                return "error";
            });

        // Assert
        onSuccessCalled.Should().BeFalse();
        onErrorCalled.Should().BeTrue();
        output.Should().Be("error");
    }

    [Fact]
    public void Then_WhenSuccess_ShouldTransformValue()
    {
        // Arrange
        ErrorOr<int> result = 5;

        // Act
        var transformed = result.Then(x => x * 2);

        // Assert
        transformed.IsSuccess.Should().BeTrue();
        transformed.Value.Should().Be(10);
    }

    [Fact]
    public void Then_WhenError_ShouldPropagateErrors()
    {
        // Arrange
        var error = Error.Validation("Test.Invalid", "Invalid value");
        ErrorOr<int> result = error;

        // Act
        var transformed = result.Then(x => x * 2);

        // Assert
        transformed.IsError.Should().BeTrue();
        transformed.FirstError.Should().Be(error);
    }

    [Fact]
    public void AccessingValue_WhenError_ShouldThrow()
    {
        // Arrange
        ErrorOr<string> result = Error.NotFound("Test.NotFound", "Not found");

        // Act
        var act = () => result.Value;

        // Assert
        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void AccessingErrors_WhenSuccess_ShouldThrow()
    {
        // Arrange
        ErrorOr<string> result = "success";

        // Act
        var act = () => result.Errors;

        // Assert
        act.Should().Throw<InvalidOperationException>();
    }
}
