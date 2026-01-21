using FluentAssertions;
using My.Api.Domain.Common.Errors;
using NetArchTest.Rules;
using System.Reflection;

namespace My.Api.ArchitectureTests;

/// <summary>
/// Architecture tests that enforce Constitution principles beyond layer dependencies.
///
/// These tests verify:
/// - Section III: Railway-Oriented Error Handling (ErrorOr pattern)
/// - Repository patterns (Unit of Work compliance)
///
/// Some tests are expected to FAIL to document existing violations for future remediation.
/// </summary>
public class ConstitutionComplianceTests
{
    private const string InfrastructureNamespace = "My.Api.Infrastructure";

    #region ErrorOr Pattern Tests (Constitution Section III)

    /// <summary>
    /// Verifies that all MediatR handlers in the Application layer return ErrorOr<T>.
    /// This enforces Constitution Section III: "Commands and queries MUST return ErrorOr<T>"
    /// </summary>
    [Fact]
    public void Handlers_ShouldReturnErrorOr()
    {
        // Arrange
        var assembly = typeof(Application.DependencyInjection).Assembly;
        var errorOrType = typeof(ErrorOr<>);

        // Get all types that implement IRequestHandler<,>
        var handlerTypes = Types.InAssembly(assembly)
            .That()
            .ImplementInterface(typeof(MediatR.IRequestHandler<,>))
            .GetTypes();

        // Act & Assert
        foreach (var handlerType in handlerTypes)
        {
            // Find the IRequestHandler<,> interface to get the return type
            var handlerInterface = handlerType.GetInterfaces()
                .FirstOrDefault(i => i.IsGenericType &&
                                     i.GetGenericTypeDefinition() == typeof(MediatR.IRequestHandler<,>));

            if (handlerInterface != null)
            {
                var responseType = handlerInterface.GetGenericArguments()[1];
                var isErrorOr = responseType.IsGenericType &&
                               responseType.GetGenericTypeDefinition() == errorOrType;

                isErrorOr.Should().BeTrue(
                    $"Handler '{handlerType.Name}' should return ErrorOr<T>, but returns '{responseType.Name}'. " +
                    "Constitution Section III mandates ErrorOr for all fallible operations.");
            }
        }
    }

    /// <summary>
    /// Verifies that all IRequest<TResponse> types in Application layer define ErrorOr<T> as response.
    /// This ensures commands and queries are designed with ErrorOr from the start.
    /// </summary>
    [Fact]
    public void RequestsInApplication_ShouldDefineErrorOrResponse()
    {
        // Arrange
        var assembly = typeof(Application.DependencyInjection).Assembly;
        var errorOrType = typeof(ErrorOr<>);

        // Get all types that implement IRequest<TResponse>
        var requestTypes = assembly.GetTypes()
            .Where(t => !t.IsAbstract && !t.IsInterface)
            .Where(t => t.GetInterfaces()
                .Any(i => i.IsGenericType &&
                          i.GetGenericTypeDefinition() == typeof(MediatR.IRequest<>)))
            .ToList();

        // Act & Assert
        foreach (var requestType in requestTypes)
        {
            var requestInterface = requestType.GetInterfaces()
                .FirstOrDefault(i => i.IsGenericType &&
                                    i.GetGenericTypeDefinition() == typeof(MediatR.IRequest<>));

            if (requestInterface != null)
            {
                var responseType = requestInterface.GetGenericArguments()[0];
                var isErrorOr = responseType.IsGenericType &&
                               responseType.GetGenericTypeDefinition() == errorOrType;

                isErrorOr.Should().BeTrue(
                    $"Request '{requestType.Name}' should define ErrorOr<T> as response type, but uses '{responseType.Name}'. " +
                    "Constitution Section III requires ErrorOr pattern for all commands and queries.");
            }
        }
    }

    #endregion

    #region Repository Pattern Tests (Unit of Work)

    /// <summary>
    /// Verifies that repository implementations do NOT call SaveChangesAsync directly.
    ///
    /// Rationale: Calling SaveChangesAsync in each repository method:
    /// - Prevents transaction batching across multiple operations
    /// - Makes Unit of Work pattern impossible
    /// - Violates the principle of persistence ignorance
    ///
    /// EXPECTED TO FAIL: This test documents the existing violation in ProductRepository
    /// and ClientRepository. The failure serves as a reminder to implement proper Unit of Work.
    /// </summary>
    [Fact]
    public void RepositoryImplementations_ShouldNotCallSaveChangesAsync()
    {
        // Arrange
        var repositoryDirectory = Path.Combine(
            GetSolutionDirectory(),
            "src",
            "My.Api.Infrastructure",
            "Persistence",
            "Repositories");

        var violations = new List<string>();

        // Act
        if (Directory.Exists(repositoryDirectory))
        {
            var repositoryFiles = Directory.GetFiles(repositoryDirectory, "*.cs");

            foreach (var file in repositoryFiles)
            {
                var content = File.ReadAllText(file);
                var fileName = Path.GetFileName(file);

                // Check for SaveChangesAsync calls (but not in comments)
                var lines = content.Split('\n');
                for (int i = 0; i < lines.Length; i++)
                {
                    var line = lines[i].Trim();
                    // Skip comments
                    if (line.StartsWith("//") || line.StartsWith("*") || line.StartsWith("///"))
                        continue;

                    if (line.Contains("SaveChangesAsync"))
                    {
                        violations.Add($"{fileName}:{i + 1} - {line.Trim()}");
                    }
                }
            }
        }

        // Assert
        violations.Should().BeEmpty(
            "Repository implementations should not call SaveChangesAsync directly. " +
            "Use Unit of Work pattern instead. Violations found:\n" +
            string.Join("\n", violations));
    }

    #endregion

    #region Helper Methods

    private static string GetSolutionDirectory()
    {
        // Start from the test assembly location and walk up to find solution
        var directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory != null && !directory.GetFiles("*.sln").Any())
        {
            directory = directory.Parent;
        }

        return directory?.FullName ?? throw new InvalidOperationException("Could not find solution directory");
    }

    #endregion
}
