# My.Api Constitution

## Core Principles

### I. Clean Architecture (Layer Dependency Rules)

The codebase MUST strictly adhere to Clean Architecture layer boundaries:

- **Domain Layer**: MUST have zero external dependencies. Contains entities, value objects,
  domain events, and domain errors only. Business logic lives here.
- **Application Layer**: MUST depend only on Domain. Contains use cases (commands/queries),
  interfaces (ports), and DTOs. No infrastructure concerns.
- **Infrastructure Layer**: MUST implement Application interfaces. Contains EF Core,
  external service clients, repositories. Dependencies point inward only.
- **Web Layer**: MUST depend on Application and Infrastructure for DI registration.
  Contains controllers, middleware, and API configuration.

**Rationale**: Enforcing the dependency rule ensures the domain remains pure and testable,
infrastructure is swappable, and the system remains maintainable at scale.

### II. Test-Driven Development (NON-NEGOTIABLE)

All feature development MUST follow the TDD cycle:

1. **Red**: Write failing tests first (unit, integration, or architecture tests as appropriate)
2. **Green**: Implement minimum code to pass the tests
3. **Refactor**: Clean up while keeping tests green

Specific requirements:
- Unit tests MUST cover domain logic and application handlers
- Integration tests MUST use Testcontainers for database operations
- Architecture tests MUST verify layer dependencies using NetArchTest
- Tests MUST be written and verified failing BEFORE implementation begins

**Rationale**: TDD ensures correctness by design, prevents regression, documents behavior,
and produces naturally decoupled code.

#### Test Categories & Responsibilities

- **Unit Tests** (`*.UnitTests`): Test Domain and Application layers in isolation.
  Mock all infrastructure dependencies. Fast execution, no external services.
- **Integration Tests** (`*.IntegrationTests`): Test Infrastructure adapters with
  real dependencies using Testcontainers. Verify EF Core, external APIs work correctly.
- **Architecture Tests** (`*.ArchitectureTests`): Verify layer dependencies via NetArchTest.
  MUST fail build if Domain references Infrastructure.
- **E2E Tests** (optional): Full system tests with performance thresholds where applicable.

#### Test Organization

Tests MUST mirror source structure:
- `src/My.Api.Domain/` → `tests/My.Api.Domain.UnitTests/`
- `src/My.Api.Application/` → `tests/My.Api.Application.UnitTests/`
- `src/My.Api.Infrastructure/` → `tests/My.Api.IntegrationTests/`

### III. Railway-Oriented Error Handling

#### Application Layer (Handlers)

Commands and queries MUST use the ErrorOr pattern for business outcomes:

- Commands and queries MUST return `ErrorOr<T>` instead of throwing exceptions
- Domain errors (not found, conflict, validation) MUST be defined as typed Error objects in the Domain layer
- Controllers MUST use pattern matching to convert ErrorOr results to HTTP responses

**Rationale**: Explicit error handling makes failure modes visible in type signatures,
eliminates hidden control flow, and forces callers to handle all outcomes.

#### Domain Layer (Entities/Aggregates)

Domain entities MAY use guard clauses that throw exceptions for invariant violations:

- Guard clauses throwing `ArgumentException` or `ArgumentNullException` are permitted for:
  - Null checks on required parameters
  - Value range violations (negative prices, empty names)
  - State invariants that should never occur if callers are well-behaved
- These represent **programming errors** (bugs), not business logic outcomes
- Handler code SHOULD validate inputs using FluentValidation before calling domain methods
- `ExceptionHandlingMiddleware` converts unhandled exceptions to 500 responses

**Rationale**: Domain guard clauses enforce invariants at the lowest level as a safety net.
Application layer uses ErrorOr for business logic outcomes (not found, duplicate, conflict).
This layered approach provides defense-in-depth: validation pipeline catches most issues,
domain guards catch programming errors that slip through.

### IV. Cloud Native & Observability

Services MUST be designed for containerized, orchestrated environments:

- **Configuration**: MUST support environment variables and configuration providers.
  Secrets MUST NOT be committed to source control. Use Azure Key Vault or similar.
- **Logging**: MUST use structured logging (Serilog) with correlation IDs.
  Logs MUST be machine-parseable (JSON format in production).
- **Health Checks**: MUST expose `/health/live` and `/health/ready` endpoints.
- **Containers**: Dockerfiles MUST use multi-stage builds. Images MUST be rootless.
- **Kubernetes**: Manifests MUST include resource limits, probes, and pod disruption budgets.

**Rationale**: Cloud native design enables horizontal scaling, zero-downtime deployments,
and operational visibility in AKS/Kubernetes environments.

#### Logging Standards

**Layer Rules**:
- Log at system boundaries (controllers, middleware, message handlers), NOT in domain
- One logger per class: `ILogger<ClassName>`
- Exceptions bubble up; log once at the boundary with full context

**Log Levels**:
- `Debug`: Detailed troubleshooting (disabled in production)
- `Information`: State changes, operation milestones
- `Warning`: Recoverable issues, degraded functionality
- `Error`: Failures affecting operation (include exception details)

**Structured Logging Requirements**:
- MUST use structured key-value pairs, NOT string interpolation
- MUST include correlation IDs (`TraceId`, `SpanId`, `RequestId`) in all logs
- MUST use consistent field names via LogKeys constants or similar pattern
- Production logs MUST be JSON format for machine parsing

**Common LogKeys** (examples):
- Context: `TraceId`, `RequestId`, `UserId`, `TenantId`
- Database: `DbOperation`, `DbTable`, `RowsAffected`
- HTTP: `HttpMethod`, `HttpPath`, `HttpStatusCode`
- Performance: `DurationMs`, `DurationSeconds`
- Errors: `ErrorType`, `ErrorMessage`

#### Logging Antipatterns (VIOLATIONS)

The following patterns are explicitly prohibited:

1. **Duplicate Error Logging**: Logging the same error at multiple layers
   ```csharp
   // WRONG: Handler logs, then controller logs again
   catch (Exception ex) { _logger.LogError(ex, "Failed"); throw; }
   // Let it bubble up, log once at boundary
   ```

2. **Missing Correlation IDs**: Logs without TraceId/RequestId
   ```csharp
   // WRONG: No context for debugging
   _logger.LogInformation("User created");
   // RIGHT: Correlation flows automatically via middleware
   ```

3. **String Interpolation in Messages**: Using f-strings breaks structured logging
   ```csharp
   // WRONG: Breaks log aggregation/querying
   _logger.LogInformation($"Created user {userId}");
   // RIGHT: Structured parameters
   _logger.LogInformation("Created user {UserId}", userId);
   ```

4. **Logging in Domain Layer**: Domain MUST remain pure
   ```csharp
   // WRONG: Logger in entity/value object
   // Domain raises events, Application/Infrastructure logs
   ```

#### Distributed Tracing

- MUST use OpenTelemetry for trace propagation
- Trace context (`TraceId`, `SpanId`) MUST flow through all layers
- Create spans for significant operations (DB calls, external APIs, message processing)
- Set span attributes for debugging: `db.table`, `http.status_code`, `error.type`

#### Metrics Standards

**RED Method** - Every service MUST expose:
- **R**ate: Request count (`_total` suffix)
- **E**rrors: Error count by type
- **D**uration: Latency histograms (`_seconds` suffix)

**Naming Convention**: `<service>_<entity>_<metric_type>_<unit>`
- Counter: `api_requests_total`
- Histogram: `api_request_duration_seconds`
- Gauge: `api_active_connections`

**Business Metrics**: Track domain-significant events
- Authentication failures (401/403 counts)
- Message processing outcomes (success/failure/retry)
- Domain operation counts (orders created, payments processed)

### V. CQRS & Command/Query Separation

All application logic MUST follow CQRS patterns with MediatR:

- **Commands**: MUST represent state-changing operations. One handler per command.
  MUST return `ErrorOr<TResult>` where TResult indicates success outcome.
- **Queries**: MUST be read-only. MUST NOT modify state. Can be optimized independently.
- **Handlers**: MUST be single-purpose. No handler may handle multiple request types.
- **Pipeline Behaviors**: Cross-cutting concerns (validation, logging) MUST use
  MediatR pipeline behaviors, not handler inheritance.

**Rationale**: CQRS enables independent scaling of read/write paths, clearer code
organization, and simplified testing of individual use cases.

## Technology Constraints

The following technology choices are mandated for consistency and maintainability:

| Category | Requirement |
|----------|-------------|
| Runtime | .NET 10 or later |
| ORM | Entity Framework Core (code-first migrations) |
| Mediator | MediatR for CQRS implementation |
| Error Handling | ErrorOr library for railway-oriented programming |
| Logging | Serilog with Seq sink for local development |
| Testing | xUnit, FluentAssertions, NSubstitute, Testcontainers |
| Architecture Tests | NetArchTest.Rules |
| API Documentation | OpenAPI/Swagger via Swashbuckle |
| Containerization | Docker with multi-stage builds |
| Orchestration | Kubernetes (AKS-compatible manifests) |

Deviations from this stack require documented justification in the plan.md Complexity Tracking
section and explicit approval.

## Development Workflow

### Commit Standards

- All commits MUST follow Conventional Commits format
- Husky pre-commit hooks enforce commit message validation
- Valid scopes: `domain`, `application`, `infrastructure`, `web`, `api`, `docker`, `ci`, `deps`

### Pull Request Process

1. Branch from `main` using pattern: `feature/###-description` or `fix/###-description`
2. All CI checks MUST pass (build, test, lint, architecture tests)
3. PR description MUST reference related spec/plan if applicable
4. Code review required before merge
5. Squash merge to `main` with conventional commit message

### Release Process

- Releases are automated via release-please on merge to `main`
- Semantic versioning based on conventional commit types:
  - `feat:` → MINOR version bump
  - `fix:` → PATCH version bump
  - `feat!:` or `fix!:` or `BREAKING CHANGE:` → MAJOR version bump

## Quality Gates

All PRs MUST pass these gates before merge:

| Gate | Requirement |
|------|-------------|
| Build | `dotnet build` succeeds with zero warnings (TreatWarningsAsErrors) |
| Unit Tests | All unit tests pass |
| Integration Tests | All integration tests pass (Testcontainers) |
| Architecture Tests | Layer dependency rules verified via NetArchTest |
| Code Coverage | Minimum 80% line coverage on Application and Domain layers |
| Linting | No analyzer warnings or style violations |

Bypassing quality gates requires explicit justification and team lead approval.

## Governance

This constitution is the authoritative source for architectural decisions and development
practices. All other documentation, PRs, and code reviews MUST comply.

### Amendment Procedure

1. Propose changes via PR to this file with detailed rationale
2. Changes require review and approval from project maintainers
3. MAJOR changes (principle removal/redefinition) require migration plan
4. Update version number according to semantic versioning:
   - MAJOR: Backward-incompatible governance changes
   - MINOR: New principles or materially expanded guidance
   - PATCH: Clarifications, typos, non-semantic refinements

### Compliance Review

- All code reviews MUST verify compliance with constitution principles
- Architecture tests provide automated verification of layer rules
- Quarterly review of constitution relevance and effectiveness recommended

### Runtime Guidance

For day-to-day development guidance beyond this constitution, refer to:
- `README.md` for project setup and commands
- `docs/` directory for detailed technical documentation
- `.specify/` for feature specifications and implementation plans

**Version**: 1.0.1 | **Ratified**: 2026-01-21 | **Last Amended**: 2026-01-21
