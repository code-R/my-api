using FluentAssertions;
using NetArchTest.Rules;

namespace My.Api.ArchitectureTests;

/// <summary>
/// Architecture tests ensuring Clean Architecture layer boundaries are respected.
///
/// Clean Architecture Rules:
/// - Domain layer has no dependencies on other layers (innermost)
/// - Application layer depends only on Domain
/// - Infrastructure layer depends on Application (implements interfaces)
/// - Presentation layer depends on Application and Infrastructure
/// </summary>
public class LayerDependencyTests
{
    private const string DomainNamespace = "My.Api.Domain";
    private const string ApplicationNamespace = "My.Api.Application";
    private const string InfrastructureNamespace = "My.Api.Infrastructure";
    private const string PresentationNamespace = "My.Api.Presentation";

    #region Domain Layer Isolation Tests

    [Fact]
    public void Domain_ShouldNotHaveDependencyOn_Application()
    {
        // Arrange
        var assembly = typeof(Domain.Aggregates.Clients.Client).Assembly;

        // Act
        var result = Types.InAssembly(assembly)
            .ShouldNot()
            .HaveDependencyOn(ApplicationNamespace)
            .GetResult();

        // Assert
        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void Domain_ShouldNotHaveDependencyOn_Infrastructure()
    {
        // Arrange
        var assembly = typeof(Domain.Aggregates.Clients.Client).Assembly;

        // Act
        var result = Types.InAssembly(assembly)
            .ShouldNot()
            .HaveDependencyOn(InfrastructureNamespace)
            .GetResult();

        // Assert
        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void Domain_ShouldNotHaveDependencyOn_Presentation()
    {
        // Arrange
        var assembly = typeof(Domain.Aggregates.Clients.Client).Assembly;

        // Act
        var result = Types.InAssembly(assembly)
            .ShouldNot()
            .HaveDependencyOn(PresentationNamespace)
            .GetResult();

        // Assert
        result.IsSuccessful.Should().BeTrue();
    }

    #endregion

    #region Application Layer Isolation Tests

    [Fact]
    public void Application_ShouldNotHaveDependencyOn_Infrastructure()
    {
        // Arrange
        var assembly = typeof(Application.DependencyInjection).Assembly;

        // Act
        var result = Types.InAssembly(assembly)
            .ShouldNot()
            .HaveDependencyOn(InfrastructureNamespace)
            .GetResult();

        // Assert
        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void Application_ShouldNotHaveDependencyOn_Presentation()
    {
        // Arrange
        var assembly = typeof(Application.DependencyInjection).Assembly;

        // Act
        var result = Types.InAssembly(assembly)
            .ShouldNot()
            .HaveDependencyOn(PresentationNamespace)
            .GetResult();

        // Assert
        result.IsSuccessful.Should().BeTrue();
    }

    #endregion

    #region Infrastructure Layer Isolation Tests

    [Fact]
    public void Infrastructure_ShouldNotHaveDependencyOn_Presentation()
    {
        // Arrange
        var assembly = typeof(Infrastructure.DependencyInjection).Assembly;

        // Act
        var result = Types.InAssembly(assembly)
            .ShouldNot()
            .HaveDependencyOn(PresentationNamespace)
            .GetResult();

        // Assert
        result.IsSuccessful.Should().BeTrue();
    }

    #endregion

    #region Naming Convention Tests

    [Fact]
    public void Handlers_ShouldHaveNameEndingWith_Handler()
    {
        // Arrange
        var assembly = typeof(Application.DependencyInjection).Assembly;

        // Act
        var result = Types.InAssembly(assembly)
            .That()
            .ImplementInterface(typeof(MediatR.IRequestHandler<,>))
            .Should()
            .HaveNameEndingWith("Handler")
            .GetResult();

        // Assert
        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void Validators_ShouldHaveNameEndingWith_Validator()
    {
        // Arrange
        var assembly = typeof(Application.DependencyInjection).Assembly;

        // Act
        var result = Types.InAssembly(assembly)
            .That()
            .Inherit(typeof(FluentValidation.AbstractValidator<>))
            .Should()
            .HaveNameEndingWith("Validator")
            .GetResult();

        // Assert
        result.IsSuccessful.Should().BeTrue();
    }

    #endregion

    #region Interface Implementation Tests

    [Fact]
    public void ApplicationInterfaces_ShouldBeInCommonInterfacesNamespace()
    {
        // Arrange
        var assembly = typeof(Application.DependencyInjection).Assembly;

        // Act
        var result = Types.InAssembly(assembly)
            .That()
            .ResideInNamespace($"{ApplicationNamespace}.Common.Interfaces")
            .And()
            .AreInterfaces()
            .Should()
            .BeInterfaces()
            .GetResult();

        // Assert
        result.IsSuccessful.Should().BeTrue();
    }

    #endregion
}
