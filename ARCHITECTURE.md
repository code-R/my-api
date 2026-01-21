# Architecture Overview

This document describes the architectural patterns and best practices implemented in this .NET 10 API template.

## Solution Structure

```
src/
├── My.Api.Domain/           # Core business logic, entities, value objects
├── My.Api.Application/      # Use cases, CQRS handlers, validation
├── My.Api.Infrastructure/   # Data access, external services
├── My.Api.Presentation/     # ASP.NET Core API controllers
└── My.Api.Analyzers/        # Roslyn analyzers for pattern enforcement

tests/
├── My.Api.Domain.UnitTests/
├── My.Api.Application.UnitTests/
├── My.Api.IntegrationTests/
├── My.Api.ArchitectureTests/
└── My.Api.Analyzers.Tests/
```

## Clean Architecture

Dependencies flow inward following the Dependency Inversion Principle:

```
Presentation → Application → Domain
     ↓              ↓
Infrastructure (implements Application interfaces)
```

### Layer Responsibilities

| Layer | Responsibility | Dependencies |
|-------|---------------|--------------|
| Domain | Entities, value objects, domain errors | None |
| Application | Use cases, validators, DTOs, interfaces | Domain |
| Infrastructure | EF Core, repositories, external services | Application |
| Presentation | Controllers, middleware, API config | Application |

## Key Patterns

### 1. CQRS with MediatR

Commands and queries are separated with dedicated handlers:

```
/UseCases/{Entity}/Commands/{CommandName}/
  - {CommandName}Command.cs       # Request record
  - {CommandName}CommandValidator.cs  # FluentValidation
  - {CommandName}CommandHandler.cs    # Handler logic

/UseCases/{Entity}/Queries/{QueryName}/
  - {QueryName}Query.cs
  - {QueryName}QueryHandler.cs
  - {EntityName}Dto.cs
```

### 2. ErrorOr Pattern (Railway-Oriented Programming)

All handlers return `ErrorOr<T>` instead of throwing exceptions:

```csharp
public async Task<ErrorOr<ProductDto>> Handle(...)
{
    if (await _repository.ExistsByNameAsync(name))
        return ProductErrors.DuplicateName(name);

    return product.Adapt<ProductDto>();
}
```

Error types map to HTTP status codes:
- `ErrorType.Validation` → 400
- `ErrorType.NotFound` → 404
- `ErrorType.Conflict` → 409
- `ErrorType.Unauthorized` → 401

### 3. Pipeline Behaviors

Cross-cutting concerns are handled via MediatR behaviors:

```
Request → LoggingBehavior → ValidationBehavior → PerformanceBehavior → Handler
```

- **LoggingBehavior**: Request/response logging with correlation IDs
- **ValidationBehavior**: FluentValidation with ErrorOr conversion
- **PerformanceBehavior**: Warns on slow requests (>500ms)

### 4. Unit of Work Pattern

Repositories do not save changes; handlers control transactions:

```csharp
// In handler
await _repository.AddAsync(entity, ct);
await _unitOfWork.SaveChangesAsync(ct);
```

### 5. Repository Pattern

Generic interface with entity-specific extensions:

```csharp
public interface IRepository<T> where T : class, IAggregateRoot
{
    Task<T?> GetByIdAsync(int id, CancellationToken ct);
    Task<IReadOnlyList<T>> GetAllAsync(CancellationToken ct);
    Task AddAsync(T entity, CancellationToken ct);
    Task UpdateAsync(T entity, CancellationToken ct);
    Task DeleteAsync(T entity, CancellationToken ct);
}

public interface IProductRepository : IRepository<Product>
{
    Task<bool> ExistsByNameAsync(string name, CancellationToken ct);
}
```

### 6. Domain-Driven Design

- **Aggregate Roots**: `Product`, `Client` implement `IAggregateRoot`
- **Factory Methods**: `Product.Create(name, price, description)`
- **Domain Errors**: Typed errors in `ProductErrors`, `ClientErrors`
- **Value Objects**: Encapsulate domain concepts

### 7. Auditing

Automatic audit trail via EF Core interceptor:

```csharp
public interface IAuditable
{
    DateTimeOffset CreatedAt { get; set; }
    string? CreatedBy { get; set; }
    DateTimeOffset? ModifiedAt { get; set; }
    string? ModifiedBy { get; set; }
}
```

### 8. Roslyn Analyzers

Compile-time enforcement of architectural rules:

| Analyzer | Purpose |
|----------|---------|
| ErrorOrReturnTypeAnalyzer | Handlers must return ErrorOr<T> |
| QueryMustNotModifyStateAnalyzer | Queries cannot mutate state |
| RepositorySaveChangesAnalyzer | Repos must not call SaveChanges |
| NoLoggingInDomainAnalyzer | Domain layer must not log |
| CqrsNamingConventionAnalyzer | Enforce naming standards |

## Testing Strategy

| Test Type | Purpose | Tools |
|-----------|---------|-------|
| Unit Tests | Handler logic, validators | xUnit, Moq, FluentAssertions |
| Integration Tests | Full HTTP request cycle | WebApplicationFactory, Testcontainers |
| Architecture Tests | Layer dependencies, naming | NetArchTest |
| Analyzer Tests | Analyzer correctness | Microsoft.CodeAnalysis.Testing |

## Configuration

### Dependency Injection

Each layer has its own `DependencyInjection.cs`:

```csharp
// Program.cs
builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration);
```

### Centralized Package Versions

All NuGet versions managed in `Directory.Packages.props` with Central Package Management.

## Big Tech Patterns (Roadmap)

Patterns used by Uber, Google, Meta that could enhance this template:

- [ ] Domain Events + Event Handlers
- [ ] Idempotency Keys
- [ ] API Versioning
- [ ] Cursor-based Pagination
- [ ] Rate Limiting
- [ ] Circuit Breaker (Polly)
- [ ] Feature Flags
- [ ] Outbox Pattern
