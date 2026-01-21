# Implementation Plan: Product CRUD API

**Branch**: `001-product-crud-api` | **Date**: 2026-01-21 | **Spec**: [spec.md](./spec.md)
**Input**: Feature specification from `/specs/001-product-crud-api/spec.md`

## Summary

Implement a basic CRUD REST API for Products following the established Clean Architecture patterns in the codebase. The feature adds a new `Product` aggregate with Create, Read (single/list), Update, and Delete operations via RESTful endpoints, using MediatR for CQRS, Entity Framework Core for persistence, and ErrorOr for railway-oriented error handling.

## Technical Context

**Language/Version**: .NET 10 (C#)
**Primary Dependencies**: MediatR, FluentValidation, Mapster, Entity Framework Core, ErrorOr
**Storage**: SQL Server via Entity Framework Core (code-first migrations)
**Testing**: xUnit, FluentAssertions, NSubstitute/Moq, Testcontainers
**Target Platform**: Linux containers (AKS-compatible)
**Project Type**: Clean Architecture (4-layer: Domain, Application, Infrastructure, Presentation)
**Performance Goals**: Response time < 2s for create, < 1s for read operations (per spec SC-001, SC-002)
**Constraints**: Must follow TDD, railway-oriented error handling, CQRS patterns
**Scale/Scope**: Single catalog, no multi-tenancy, no product variants

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

| Principle | Status | Implementation Notes |
|-----------|--------|---------------------|
| I. Clean Architecture | ✅ PASS | Domain: Product entity, errors. Application: Commands/Queries/DTOs. Infrastructure: Repository, EF Config. Presentation: ProductsController |
| II. TDD (NON-NEGOTIABLE) | ✅ PASS | Domain unit tests → Application handler tests (mocked) → Integration tests (Testcontainers) |
| III. Railway-Oriented Error Handling | ✅ PASS | All handlers return `ErrorOr<T>`, ProductErrors class in Domain |
| IV. Cloud Native & Observability | ✅ PASS | Logging at controller boundaries, structured logging via Serilog |
| V. CQRS & MediatR | ✅ PASS | CreateProductCommand, GetProductQuery, GetProductsQuery, UpdateProductCommand, DeleteProductCommand |

**Gate Result**: ✅ All gates pass. No violations requiring justification.

## Project Structure

### Documentation (this feature)

```text
specs/001-product-crud-api/
├── plan.md              # This file
├── research.md          # Phase 0 output - technology decisions
├── data-model.md        # Phase 1 output - Product entity design
├── quickstart.md        # Phase 1 output - development guide
├── contracts/           # Phase 1 output - OpenAPI spec
│   └── products-api.yaml
├── checklists/          # Validation checklists
│   └── requirements.md
└── tasks.md             # Phase 2 output (via /speckit.tasks)
```

### Source Code (repository root)

```text
src/
├── My.Api.Domain/
│   └── Aggregates/Products/
│       ├── Product.cs              # Aggregate root entity
│       ├── ProductId.cs            # Strongly-typed ID (optional)
│       └── ProductErrors.cs        # Domain error definitions
├── My.Api.Application/
│   └── UseCases/Products/
│       ├── Commands/
│       │   ├── CreateProduct/
│       │   │   ├── CreateProductCommand.cs
│       │   │   ├── CreateProductCommandHandler.cs
│       │   │   └── CreateProductCommandValidator.cs
│       │   ├── UpdateProduct/
│       │   │   ├── UpdateProductCommand.cs
│       │   │   ├── UpdateProductCommandHandler.cs
│       │   │   └── UpdateProductCommandValidator.cs
│       │   └── DeleteProduct/
│       │       ├── DeleteProductCommand.cs
│       │       └── DeleteProductCommandHandler.cs
│       └── Queries/
│           ├── GetProduct/
│           │   ├── GetProductQuery.cs
│           │   ├── GetProductQueryHandler.cs
│           │   └── ProductDto.cs
│           └── GetProducts/
│               ├── GetProductsQuery.cs
│               └── GetProductsQueryHandler.cs
│   └── Common/Interfaces/
│       └── IProductRepository.cs
├── My.Api.Infrastructure/
│   └── Persistence/
│       ├── AppDbContext.cs         # Add DbSet<Product>
│       ├── Configurations/
│       │   └── ProductConfiguration.cs
│       └── Repositories/
│           └── ProductRepository.cs
└── My.Api.Presentation/
    └── Controllers/
        └── ProductsController.cs

tests/
├── My.Api.Domain.UnitTests/
│   └── Aggregates/Products/
│       └── ProductTests.cs
├── My.Api.Application.UnitTests/
│   └── UseCases/Products/
│       ├── CreateProductCommandHandlerTests.cs
│       ├── GetProductQueryHandlerTests.cs
│       └── [other handler tests]
└── My.Api.IntegrationTests/
    └── Products/
        └── ProductsControllerTests.cs
```

**Structure Decision**: Uses existing Clean Architecture 4-layer structure, adding Product aggregate following the established Client pattern.

## Complexity Tracking

> No violations requiring justification. Design follows established patterns.

| Aspect | Decision | Rationale |
|--------|----------|-----------|
| No strongly-typed ProductId | Use `int` directly | Matches existing Client pattern; can add later if needed |
| No pagination | Return all products | Per spec assumption; standard pagination can be added as enhancement |
| Soft delete | Not implemented | Not in spec requirements; can add via ISoftDeletable if needed |
