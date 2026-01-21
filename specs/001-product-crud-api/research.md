# Research: Product CRUD API

**Feature**: 001-product-crud-api
**Date**: 2026-01-21
**Status**: Complete

## Overview

This document captures technology decisions and research findings for implementing the Product CRUD API feature.

## Decisions

### 1. Entity Design Pattern

**Decision**: Follow the existing `Client` entity pattern with factory methods and encapsulated mutations.

**Rationale**:
- Maintains consistency with existing codebase patterns
- Entity has private setters with public mutation methods for controlled state changes
- Uses `IAggregateRoot`, `IEntity<int>`, and `IAuditable` interfaces
- Factory method `Product.Create()` ensures valid initial state

**Alternatives Considered**:
| Alternative | Rejected Because |
|-------------|-----------------|
| Public setters | Breaks encapsulation, allows invalid state transitions |
| Record types | Records are immutable; entities need controlled mutability |
| Anemic domain model | Violates DDD principles established in constitution |

### 2. ID Strategy

**Decision**: Use `int` as Product identifier (same as Client).

**Rationale**:
- Consistent with existing `Client` entity which uses `int Id`
- Database auto-increment is simple and efficient
- Strongly-typed `ProductId` can be added later if cross-aggregate references become complex

**Alternatives Considered**:
| Alternative | Rejected Because |
|-------------|-----------------|
| GUID | Over-engineering for simple CRUD; adds complexity without benefit |
| Strongly-typed ProductId | Not needed yet; Client doesn't use it in practice |

### 3. Repository Pattern

**Decision**: Implement `IProductRepository` interface in Application layer, `ProductRepository` in Infrastructure.

**Rationale**:
- Follows established `IClientRepository`/`ClientRepository` pattern
- Enables unit testing handlers with mocked repositories
- Clean Architecture boundary preserved

**Methods Required**:
- `GetByIdAsync(int id)` - Single product retrieval
- `GetAllAsync()` - List all products
- `AddAsync(Product)` - Create new product
- `UpdateAsync(Product)` - Update existing product
- `DeleteAsync(Product)` - Remove product
- `ExistsByNameAsync(string name)` - Duplicate name check

### 4. Validation Strategy

**Decision**: Use FluentValidation with MediatR pipeline behavior for request validation.

**Rationale**:
- Consistent with existing `CreateClientCommandValidator` pattern
- Validation happens before handler execution via `ValidationBehavior`
- Clear separation: FluentValidation for input validation, domain for business rules

**Validation Rules**:
| Field | Rules |
|-------|-------|
| Name | Required, max 200 chars |
| Description | Optional, max 2000 chars |
| Price | Required, >= 0, max 2 decimal places |

### 5. Error Handling

**Decision**: Define `ProductErrors` static class in Domain layer with typed errors.

**Rationale**:
- Follows `ClientErrors` pattern exactly
- Errors are domain concepts (NotFound, DuplicateName, etc.)
- Controllers convert ErrorOr results to appropriate HTTP status codes

**Error Types**:
- `ProductErrors.NotFound(int id)` → 404
- `ProductErrors.DuplicateName(string name)` → 409 (optional, if uniqueness required)
- Validation errors → 400 (via ValidationBehavior)

### 6. Soft Delete vs Hard Delete

**Decision**: Implement hard delete for initial version.

**Rationale**:
- Spec requirement (FR-008) says "allow deletion" without soft delete requirement
- Keeps implementation simple
- Soft delete can be added later by implementing `ISoftDeletable` (pattern exists)

**Migration Path**: If soft delete needed later:
1. Add `ISoftDeletable` interface to Product
2. Add query filter in ProductConfiguration
3. Change DeleteAsync to set IsDeleted flag

### 7. API Contract Style

**Decision**: RESTful endpoints following existing controller patterns.

**Endpoints**:
| Method | Path | Description |
|--------|------|-------------|
| POST | `/api/products` | Create product |
| GET | `/api/products/{id}` | Get single product |
| GET | `/api/products` | List all products |
| PUT | `/api/products/{id}` | Update product |
| DELETE | `/api/products/{id}` | Delete product |

### 8. Testing Strategy

**Decision**: Three-layer testing following constitution requirements.

| Layer | Test Type | Scope |
|-------|-----------|-------|
| Domain | Unit tests | Product entity behavior (Create, Update methods) |
| Application | Unit tests | Handler logic with mocked repositories |
| Integration | E2E tests | Full API tests with Testcontainers SQL Server |

**TDD Sequence**:
1. Write failing domain tests for Product entity
2. Implement Product entity to pass tests
3. Write failing handler tests with mocked repos
4. Implement handlers to pass tests
5. Write failing integration tests
6. Wire up infrastructure (repo, controller)

## Dependencies

No new NuGet packages required. Feature uses existing dependencies:
- MediatR (CQRS)
- FluentValidation (validation)
- Mapster (DTO mapping)
- Entity Framework Core (persistence)
- ErrorOr (error handling)

## Open Questions

None. All technical decisions resolved based on existing patterns.
