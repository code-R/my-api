# Tasks: Product CRUD API

**Input**: Design documents from `/specs/001-product-crud-api/`
**Prerequisites**: plan.md ✓, spec.md ✓, research.md ✓, data-model.md ✓, contracts/ ✓

**Testing Approach**: BDD-style + TDD (tests written first, must fail before implementation)
**Task Granularity**: ≤200 lines of code per task (excluding docs, dependencies)

## Format: `[ID] [P?] [Story?] Description`

- **[P]**: Can run in parallel (different files, no dependencies)
- **[Story]**: Which user story this task belongs to (US1-US5)
- All paths relative to repository root

---

## Phase 1: Setup

**Purpose**: Verify project structure and dependencies are in place

- [x] T001 Verify Clean Architecture project structure exists (src/My.Api.Domain, Application, Infrastructure, Presentation)
- [x] T002 Verify test project structure exists (tests/My.Api.Domain.UnitTests, Application.UnitTests, IntegrationTests)

---

## Phase 2: Foundational (Domain Layer)

**Purpose**: Core domain entities and errors - MUST complete before ANY user story

**⚠️ CRITICAL**: No user story work can begin until this phase is complete

### Domain Entity (TDD)

- [x] T003 Write failing unit tests for Product entity (Create, UpdateName, UpdatePrice, UpdateDescription, validation) in tests/My.Api.Domain.UnitTests/Aggregates/Products/ProductTests.cs
- [x] T004 Implement Product aggregate root entity in src/My.Api.Domain/Aggregates/Products/Product.cs
- [x] T005 Implement ProductErrors static class in src/My.Api.Domain/Aggregates/Products/ProductErrors.cs

### Application Layer Contracts

- [x] T006 [P] Define IProductRepository interface in src/My.Api.Application/Common/Interfaces/IProductRepository.cs
- [x] T007 [P] Define ProductDto record in src/My.Api.Application/UseCases/Products/Queries/GetProduct/ProductDto.cs

### Infrastructure Layer

- [x] T008 Implement ProductConfiguration (EF Core) in src/My.Api.Infrastructure/Persistence/Configurations/ProductConfiguration.cs
- [x] T009 Add DbSet<Product> to AppDbContext in src/My.Api.Infrastructure/Persistence/AppDbContext.cs
- [x] T010 Implement ProductRepository in src/My.Api.Infrastructure/Persistence/Repositories/ProductRepository.cs
- [x] T011 Register IProductRepository in DI container in src/My.Api.Infrastructure/DependencyInjection.cs

### Presentation Layer Setup

- [x] T012 Create ProductsController skeleton with constructor injection in src/My.Api.Presentation/Controllers/ProductsController.cs

**Checkpoint**: Foundation ready - user story implementation can now begin

---

## Phase 3: User Story 1 - Create a New Product (Priority: P1) 🎯 MVP

**Goal**: Allow product managers to create new products in the catalog

**Independent Test**: Submit product information and verify it was saved with a new identifier

**Acceptance Scenarios**:
1. Given valid product info (name, price, description), When create, Then product created with ID
2. Given missing required field (no name), When create, Then validation error
3. Given invalid price (negative), When create, Then validation error

### Tests for US1

- [x] T013 [US1] Write failing BDD tests for CreateProductCommandHandler (3 scenarios: valid create, missing name, negative price) in tests/My.Api.Application.UnitTests/UseCases/Products/CreateProductCommandHandlerTests.cs

### Implementation for US1

- [x] T014 [US1] Implement CreateProductCommand record in src/My.Api.Application/UseCases/Products/Commands/CreateProduct/CreateProductCommand.cs
- [x] T015 [US1] Implement CreateProductCommandValidator in src/My.Api.Application/UseCases/Products/Commands/CreateProduct/CreateProductCommandValidator.cs
- [x] T016 [US1] Implement CreateProductCommandHandler to pass tests in src/My.Api.Application/UseCases/Products/Commands/CreateProduct/CreateProductCommandHandler.cs
- [x] T017 [US1] Add POST /api/products endpoint to ProductsController in src/My.Api.Presentation/Controllers/ProductsController.cs

**Checkpoint**: User Story 1 complete - can create products via POST /api/products

---

## Phase 4: User Story 2 - Retrieve Product Details (Priority: P1)

**Goal**: Allow users to retrieve details of a specific product by ID

**Independent Test**: Request a known product ID and verify returned information matches

**Acceptance Scenarios**:
1. Given product exists, When request by ID, Then return product details
2. Given product does not exist, When request by ID, Then return 404 not found

### Tests for US2

- [x] T018 [US2] Write failing BDD tests for GetProductQueryHandler (2 scenarios: found, not found) in tests/My.Api.Application.UnitTests/UseCases/Products/GetProductQueryHandlerTests.cs

### Implementation for US2

- [x] T019 [US2] Implement GetProductQuery record in src/My.Api.Application/UseCases/Products/Queries/GetProduct/GetProductQuery.cs
- [x] T020 [US2] Implement GetProductQueryHandler to pass tests in src/My.Api.Application/UseCases/Products/Queries/GetProduct/GetProductQueryHandler.cs
- [x] T021 [US2] Add GET /api/products/{id} endpoint to ProductsController in src/My.Api.Presentation/Controllers/ProductsController.cs

**Checkpoint**: User Stories 1 & 2 complete - can create and retrieve products

---

## Phase 5: User Story 3 - List All Products (Priority: P2)

**Goal**: Allow users to view a list of all available products

**Independent Test**: Create several products, then retrieve list and verify all are included

**Acceptance Scenarios**:
1. Given multiple products exist, When list all, Then return collection with all products
2. Given no products exist, When list all, Then return empty collection (not error)

### Tests for US3

- [x] T022 [US3] Write failing BDD tests for GetProductsQueryHandler (2 scenarios: multiple products, empty list) in tests/My.Api.Application.UnitTests/UseCases/Products/GetProductsQueryHandlerTests.cs

### Implementation for US3

- [x] T023 [US3] Implement GetProductsQuery record in src/My.Api.Application/UseCases/Products/Queries/GetProducts/GetProductsQuery.cs
- [x] T024 [US3] Implement GetProductsQueryHandler to pass tests in src/My.Api.Application/UseCases/Products/Queries/GetProducts/GetProductsQueryHandler.cs
- [x] T025 [US3] Add GET /api/products endpoint to ProductsController in src/My.Api.Presentation/Controllers/ProductsController.cs

**Checkpoint**: User Stories 1-3 complete - full read capability

---

## Phase 6: User Story 4 - Update Product Information (Priority: P2)

**Goal**: Allow product managers to update existing product information

**Independent Test**: Modify product details and verify changes were persisted

**Acceptance Scenarios**:
1. Given product exists, When submit updated info, Then product updated with confirmation
2. Given product does not exist, When update, Then return 404 not found
3. Given invalid data (empty name), When update, Then return validation error

### Tests for US4

- [x] T026 [US4] Write failing BDD tests for UpdateProductCommandHandler (3 scenarios: valid update, not found, validation error) in tests/My.Api.Application.UnitTests/UseCases/Products/UpdateProductCommandHandlerTests.cs

### Implementation for US4

- [x] T027 [US4] Implement UpdateProductCommand record in src/My.Api.Application/UseCases/Products/Commands/UpdateProduct/UpdateProductCommand.cs
- [x] T028 [US4] Implement UpdateProductCommandValidator in src/My.Api.Application/UseCases/Products/Commands/UpdateProduct/UpdateProductCommandValidator.cs
- [x] T029 [US4] Implement UpdateProductCommandHandler to pass tests in src/My.Api.Application/UseCases/Products/Commands/UpdateProduct/UpdateProductCommandHandler.cs
- [x] T030 [US4] Add PUT /api/products/{id} endpoint to ProductsController in src/My.Api.Presentation/Controllers/ProductsController.cs

**Checkpoint**: User Stories 1-4 complete - full CRUD except delete

---

## Phase 7: User Story 5 - Delete a Product (Priority: P3)

**Goal**: Allow product managers to remove discontinued products

**Independent Test**: Delete a product and verify it is no longer retrievable

**Acceptance Scenarios**:
1. Given product exists, When delete, Then product removed with confirmation
2. Given product does not exist, When delete, Then return 404 not found

### Tests for US5

- [x] T031 [US5] Write failing BDD tests for DeleteProductCommandHandler (2 scenarios: successful delete, not found) in tests/My.Api.Application.UnitTests/UseCases/Products/DeleteProductCommandHandlerTests.cs

### Implementation for US5

- [x] T032 [US5] Implement DeleteProductCommand record in src/My.Api.Application/UseCases/Products/Commands/DeleteProduct/DeleteProductCommand.cs
- [x] T033 [US5] Implement DeleteProductCommandHandler to pass tests in src/My.Api.Application/UseCases/Products/Commands/DeleteProduct/DeleteProductCommandHandler.cs
- [x] T034 [US5] Add DELETE /api/products/{id} endpoint to ProductsController in src/My.Api.Presentation/Controllers/ProductsController.cs

**Checkpoint**: All user stories complete - full CRUD functionality

---

## Phase 8: Polish & Integration Testing

**Purpose**: End-to-end validation and cross-cutting concerns

- [x] T035 [P] Write integration tests for all endpoints using Testcontainers in tests/My.Api.IntegrationTests/Products/ProductsControllerTests.cs
- [x] T036 Add structured logging at controller boundaries in src/My.Api.Presentation/Controllers/ProductsController.cs
- [x] T037 Run quickstart.md validation (all verification steps pass)

---

## Dependencies & Execution Order

### Phase Dependencies

```
Phase 1 (Setup) → Phase 2 (Foundational) → Phases 3-7 (User Stories) → Phase 8 (Polish)
                         ↓
              BLOCKS all user stories
```

### User Story Dependencies

| Story | Priority | Can Start After | Dependencies |
|-------|----------|-----------------|--------------|
| US1 - Create | P1 | Phase 2 complete | None (MVP) |
| US2 - Get | P1 | Phase 2 complete | None |
| US3 - List | P2 | Phase 2 complete | None |
| US4 - Update | P2 | Phase 2 complete | None |
| US5 - Delete | P3 | Phase 2 complete | None |

### TDD Workflow Within Each Story

```
Write Failing Tests → Implement Command/Query → Implement Handler → Add Controller Endpoint
        ↓                      ↓                      ↓                      ↓
    Must FAIL            Make compile            Pass tests           Wire up HTTP
```

### Parallel Opportunities

**Within Foundational Phase:**
- T006 and T007 can run in parallel (different files, no dependencies)

**Across User Stories (if team capacity allows):**
- After Phase 2 completes, US1-US5 can theoretically start in parallel
- Recommended: Complete US1 first as MVP, then parallelize US2-US5

**Within Each Story:**
- Command/Validator can be combined if small enough (≤200 lines total)

---

## Parallel Example: Foundational Phase

```bash
# After T005 completes, these can run in parallel:
Task T006: "Define IProductRepository interface"
Task T007: "Define ProductDto record"
```

## Parallel Example: After Phase 2

```bash
# If multiple developers available:
Developer A: Phase 3 (US1 - Create)
Developer B: Phase 4 (US2 - Get)

# Or sequential for single developer:
Phase 3 → Phase 4 → Phase 5 → Phase 6 → Phase 7
```

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Complete Phase 1: Setup (T001-T002)
2. Complete Phase 2: Foundational (T003-T012)
3. Complete Phase 3: User Story 1 (T013-T017)
4. **STOP and VALIDATE**: Can create products via POST /api/products
5. Deploy/demo if ready

### Incremental Delivery

| Milestone | User Stories | Capability |
|-----------|--------------|------------|
| MVP | US1 | Create products |
| v0.2 | US1, US2 | Create + Get single |
| v0.3 | US1-US3 | Full read capability |
| v0.4 | US1-US4 | Create + Read + Update |
| v1.0 | US1-US5 | Full CRUD |

### Single Developer Execution

1. Phase 1 → Phase 2 → Phase 3 (MVP checkpoint)
2. Phase 4 → Phase 5 (read capability checkpoint)
3. Phase 6 → Phase 7 → Phase 8 (full CRUD)

---

## Notes

- **TDD**: Write tests FIRST, verify they FAIL, then implement
- **≤200 lines**: Each task produces at most 200 lines of code
- **Atomic commits**: Commit after each task completion
- **BDD style**: Use Given/When/Then in test method names and structure
- **ErrorOr**: All handlers return `ErrorOr<T>` for railway-oriented error handling
- **Checkpoints**: Stop at any checkpoint to validate independently
