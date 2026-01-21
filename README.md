# My.Api

A clean architecture API service

A .NET 10.0 API implementing Clean Architecture with DDD, CQRS, and ErrorOr patterns.

## Quick Start

```bash
# Start development environment
make dev

# View all available commands
make help
```

## Architecture

This project follows **Clean Architecture**, which provides clear separation between business logic and external concerns through concentric layers with dependencies pointing inward.

```
src/
├── My.Api.Domain/                # Core Domain Layer (innermost)
│   ├── Aggregates/                                   # Aggregate roots by feature
│   │   └── [Feature]/                                # Entity, ID, errors
│   └── Common/                                       # Shared domain primitives
│       ├── Errors/                                   # ErrorOr pattern implementation
│       ├── Interfaces/                               # IEntity, IAuditable, etc.
│       └── ValueObjects/                             # Strongly-typed IDs
│
├── My.Api.Application/           # Application Layer
│   ├── Common/                                       # Cross-cutting concerns
│   │   ├── Behaviors/                                # MediatR pipeline behaviors
│   │   ├── Interfaces/                               # IRepository, ICurrentUserService
│   │   └── Mappings/                                 # Mapster configuration
│   └── UseCases/                                     # Use Cases (CQRS handlers)
│       └── [Feature]/
│           ├── Commands/                             # Write operations
│           └── Queries/                              # Read operations
│
├── My.Api.Infrastructure/        # Infrastructure Layer
│   ├── Persistence/                                  # EF Core implementation
│   │   ├── Configurations/                           # Entity configurations
│   │   ├── Interceptors/                             # Audit interceptors
│   │   └── Repositories/                             # Repository implementations
│   └── Services/                                     # External services
│       └── Identity/                                 # CurrentUserService
│
└── My.Api.Presentation/          # Presentation Layer (outermost)
    ├── Controllers/                                  # API endpoints
    ├── Middleware/                                   # Exception handling, correlation IDs
    └── Extensions/                                   # Health checks, Swagger
```

### Clean Architecture Principles

1. **Domain Layer**: Contains enterprise business rules. No dependencies on other layers.
2. **Application Layer**: Contains application business rules. Depends only on Domain.
3. **Infrastructure Layer**: Contains external concerns (database, services). Implements interfaces from Application.
4. **Presentation Layer**: Contains API concerns. References Application and Infrastructure.

```
                    ┌─────────────────────────────────┐
                    │         Presentation            │
                    │    (Controllers, Middleware)    │
                    └───────────────┬─────────────────┘
                                    │
                    ┌───────────────┴─────────────────┐
                    │         Infrastructure          │
                    │   (EF Core, External Services)  │
                    └───────────────┬─────────────────┘
                                    │
                    ┌───────────────┴─────────────────┐
                    │          Application            │
                    │      (Use Cases, CQRS)          │
                    └───────────────┬─────────────────┘
                                    │
                    ┌───────────────┴─────────────────┐
                    │            Domain               │
                    │   (Entities, Value Objects)     │
                    └─────────────────────────────────┘
                              (innermost)
```

**Dependency Rule:** Dependencies can only point inward. The Domain layer has no dependencies.

## Development Workflow

### Make Commands

| Command | Description |
|---------|-------------|
| `make dev` | Start infrastructure + run API with hot reload |
| `make watch` | Run API with hot reload (no infrastructure) |
| `make build` | Build the solution |
| `make test` | Run all tests |
| `make test-unit` | Run unit tests only |
| `make test-int` | Run integration tests only |
| `make test-arch` | Run architecture tests only |
| `make coverage` | Run tests with coverage report |
| `make up` | Start all Docker containers |
| `make down` | Stop all Docker containers |
| `make infra` | Start infrastructure only (SQL Server, Seq) |
| `make clean` | Clean build outputs |
| `make lint` | Run code analysis |
| `make format` | Format code |
| `make urls` | Show service URLs |
| `make status` | Show Docker container status |
| `make help` | Show all available commands |

### Service URLs

- **API**: http://localhost:8080
- **Swagger UI**: http://localhost:8080/swagger
- **Seq Logging**: http://localhost:5341
- **Health**: http://localhost:8080/api/health

## TDD Workflow

This project follows Test-Driven Development (TDD):

```
RED → GREEN → REFACTOR
```

1. **Write a failing test** that defines the expected behavior
2. **Write minimal code** to make the test pass
3. **Refactor** while keeping tests green
4. **Repeat**

### Test Structure

| Project | Purpose |
|---------|---------|
| `My.Api.Domain.UnitTests` | Domain entity and value object tests |
| `My.Api.Application.UnitTests` | Application use case tests |
| `My.Api.IntegrationTests` | API integration tests with Testcontainers |
| `My.Api.ArchitectureTests` | Clean Architecture constraint enforcement |

### Running Tests

```bash
# Run all tests
make test

# Run unit tests with watch mode
dotnet watch test --project tests/My.Api.Application.UnitTests

# Run specific test
dotnet test --filter "FullyQualifiedName~CreateClientHandler"
```

## SpecKit Workflow

This project uses spec-driven development for feature planning:

```
specs/
├── constitution.md              # Architecture principles & decisions
├── features/                    # Feature specifications
│   └── [feature-name].md
├── plans/                       # Implementation plans
│   └── [plan-name].md
└── tasks/                       # Task breakdowns
    └── [task-name].md
```

### Workflow

1. **Write Spec**: Document the feature in `specs/features/[feature-name].md`
2. **Create Plan**: Break down implementation in `specs/plans/`
3. **Write Tests**: Create failing tests that validate the spec
4. **Implement**: Write code to make tests pass
5. **Refactor**: Clean up while maintaining green tests

## Commit Conventions

This project enforces [Conventional Commits](https://www.conventionalcommits.org/) via Husky and Commitlint.

### Format

```
<type>(<scope>): <description>

[optional body]

[optional footer(s)]
```

### Types

| Type | Description |
|------|-------------|
| `feat` | New feature |
| `fix` | Bug fix |
| `docs` | Documentation only |
| `style` | Formatting, no code change |
| `refactor` | Code refactoring |
| `perf` | Performance improvement |
| `test` | Adding tests |
| `build` | Build system changes |
| `ci` | CI configuration |
| `chore` | Maintenance tasks |
| `revert` | Revert previous commit |

### Scopes

`domain`, `application`, `infrastructure`, `presentation`, `api`, `docker`, `ci`, `deps`, `tests`, `docs`, `specs`

### Examples

```bash
# Feature
git commit -m "feat(domain): add Client aggregate with validation"

# Bug fix
git commit -m "fix(presentation): handle null reference in CreateClient endpoint"

# Tests
git commit -m "test(application): add unit tests for CreateClientHandler"

# Breaking change
git commit -m "feat(api)!: rename /clients to /customers

BREAKING CHANGE: API endpoint renamed"
```

## Release Process

This project uses [release-please](https://github.com/googleapis/release-please) for semantic versioning.

### How It Works

1. **Conventional commits** are analyzed automatically
2. **Release PR** is created/updated with changelog
3. **Merge PR** to create a new release with version tag

### Version Bumps

| Commit Type | Version Bump |
|-------------|--------------|
| `feat` | Minor (0.X.0) |
| `fix` | Patch (0.0.X) |
| `feat!` or `BREAKING CHANGE` | Major (X.0.0) |

### Manual Release

Releases are automatic on merge to `main`. The CI pipeline:
1. Runs tests
2. Creates release PR (if changes)
3. On PR merge: creates GitHub release + tag

## Key Patterns

### ErrorOr Pattern

Railway-oriented error handling without exceptions:

```csharp
public async Task<ErrorOr<ClientDto>> Handle(GetClientQuery query, CancellationToken ct)
{
    var client = await _repository.GetByIdAsync(query.Id, ct);

    if (client is null)
        return ClientErrors.NotFound(query.Id);  // Returns error

    return client.Adapt<ClientDto>();  // Returns success
}
```

### CQRS with MediatR

Commands and queries are explicit objects:

```csharp
// Query
public record GetClientQuery(int Id) : IRequest<ErrorOr<ClientDto>>;

// Command
public record CreateClientCommand(string Name, string Identifier) : IRequest<ErrorOr<ClientDto>>;
```

### Pipeline Behaviors

Cross-cutting concerns via MediatR pipeline:
- `ValidationBehavior` - FluentValidation integration
- `LoggingBehavior` - Request/response logging
- `PerformanceBehavior` - Slow query detection

## Project Structure

| Project | Purpose |
|---------|---------|
| `My.Api.Domain` | Entities, value objects, domain errors (no dependencies) |
| `My.Api.Application` | Commands, queries, handlers, interfaces |
| `My.Api.Infrastructure` | EF Core, repositories, external services |
| `My.Api.Presentation` | Controllers, middleware, HTTP configuration |

## Technology Stack

| Category | Technology |
|----------|------------|
| **Runtime** | .NET 10.0 |
| **CQRS** | MediatR |
| **Validation** | FluentValidation |
| **Mapping** | Mapster |
| **ORM** | Entity Framework Core |
| **Database** | SQL Server |
| **Logging** | Serilog + Seq |
| **Testing** | xUnit, FluentAssertions, Moq |
| **Integration Tests** | Testcontainers |
| **Architecture Tests** | NetArchTest |
| **Commit Hooks** | Husky + Commitlint |
| **Releases** | release-please |

## Prerequisites

- .NET 10.0 SDK
- Docker (for local development)
- Node.js (for commit hooks)

## Author

Developer <developer@example.com>

## License

MIT
