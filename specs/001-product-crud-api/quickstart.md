# Quickstart: Product CRUD API

**Feature**: 001-product-crud-api
**Date**: 2026-01-21

## Prerequisites

- .NET 10 SDK
- Docker (for Testcontainers and local SQL Server)
- IDE: Visual Studio 2025, VS Code with C# extension, or Rider

## Development Setup

### 1. Clone and checkout feature branch

```bash
git checkout 001-product-crud-api
```

### 2. Restore dependencies

```bash
dotnet restore
```

### 3. Start local infrastructure

```bash
docker-compose up -d
```

This starts:
- SQL Server for local development
- Seq for log aggregation (http://localhost:5341)

### 4. Run database migrations

```bash
dotnet ef database update --project src/My.Api.Infrastructure --startup-project src/My.Api.Presentation
```

### 5. Run the API

```bash
dotnet run --project src/My.Api.Presentation
```

API available at: https://localhost:5001 (or http://localhost:5000)
Swagger UI: https://localhost:5001/swagger

## TDD Development Workflow

Follow this sequence when implementing the feature:

### Step 1: Domain Layer (Red → Green → Refactor)

```bash
# Write failing tests first
dotnet test tests/My.Api.Domain.UnitTests --filter "FullyQualifiedName~Products"

# Implement Product entity to pass tests
# Refactor while keeping tests green
```

### Step 2: Application Layer (Red → Green → Refactor)

```bash
# Write failing handler tests with mocked repos
dotnet test tests/My.Api.Application.UnitTests --filter "FullyQualifiedName~Products"

# Implement handlers to pass tests
# Refactor while keeping tests green
```

### Step 3: Infrastructure & Integration (Red → Green → Refactor)

```bash
# Write failing integration tests
dotnet test tests/My.Api.IntegrationTests --filter "FullyQualifiedName~Products"

# Implement repository, EF config, controller
# Refactor while keeping tests green
```

## Running Tests

### All tests

```bash
dotnet test
```

### Specific test projects

```bash
# Domain unit tests (fast)
dotnet test tests/My.Api.Domain.UnitTests

# Application unit tests (fast)
dotnet test tests/My.Api.Application.UnitTests

# Integration tests (requires Docker for Testcontainers)
dotnet test tests/My.Api.IntegrationTests

# Architecture tests
dotnet test tests/My.Api.ArchitectureTests
```

### Watch mode (continuous testing)

```bash
dotnet watch test --project tests/My.Api.Domain.UnitTests
```

## API Testing

### Using Swagger UI

1. Navigate to https://localhost:5001/swagger
2. Use the "Try it out" feature for each endpoint

### Using curl

```bash
# Create a product
curl -X POST https://localhost:5001/api/products \
  -H "Content-Type: application/json" \
  -d '{"name": "Widget Pro", "description": "A great widget", "price": 29.99}'

# Get a product
curl https://localhost:5001/api/products/1

# List all products
curl https://localhost:5001/api/products

# Update a product
curl -X PUT https://localhost:5001/api/products/1 \
  -H "Content-Type: application/json" \
  -d '{"name": "Widget Pro Plus", "description": "An even better widget", "price": 39.99}'

# Delete a product
curl -X DELETE https://localhost:5001/api/products/1
```

### Using REST Client (VS Code)

Create a file `requests.http`:

```http
### Create Product
POST https://localhost:5001/api/products
Content-Type: application/json

{
  "name": "Widget Pro",
  "description": "A great widget",
  "price": 29.99
}

### Get Product
GET https://localhost:5001/api/products/1

### List Products
GET https://localhost:5001/api/products

### Update Product
PUT https://localhost:5001/api/products/1
Content-Type: application/json

{
  "name": "Widget Pro Plus",
  "description": "An even better widget",
  "price": 39.99
}

### Delete Product
DELETE https://localhost:5001/api/products/1
```

## Creating EF Core Migration

After implementing the Product entity and configuration:

```bash
dotnet ef migrations add AddProduct \
  --project src/My.Api.Infrastructure \
  --startup-project src/My.Api.Presentation \
  --output-dir Persistence/Migrations
```

## Troubleshooting

### Tests fail with "Could not load file or assembly"

```bash
dotnet clean && dotnet build
```

### Integration tests fail to connect to database

Ensure Docker is running and Testcontainers can pull the SQL Server image:

```bash
docker pull mcr.microsoft.com/mssql/server:2022-latest
```

### EF Core migration fails

Check connection string in `appsettings.Development.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost,1433;Database=MyApi;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True"
  }
}
```

## File Checklist

When implementation is complete, verify these files exist:

**Domain Layer**:
- [ ] `src/My.Api.Domain/Aggregates/Products/Product.cs`
- [ ] `src/My.Api.Domain/Aggregates/Products/ProductErrors.cs`

**Application Layer**:
- [ ] `src/My.Api.Application/Common/Interfaces/IProductRepository.cs`
- [ ] `src/My.Api.Application/UseCases/Products/Commands/CreateProduct/*`
- [ ] `src/My.Api.Application/UseCases/Products/Commands/UpdateProduct/*`
- [ ] `src/My.Api.Application/UseCases/Products/Commands/DeleteProduct/*`
- [ ] `src/My.Api.Application/UseCases/Products/Queries/GetProduct/*`
- [ ] `src/My.Api.Application/UseCases/Products/Queries/GetProducts/*`

**Infrastructure Layer**:
- [ ] `src/My.Api.Infrastructure/Persistence/Configurations/ProductConfiguration.cs`
- [ ] `src/My.Api.Infrastructure/Persistence/Repositories/ProductRepository.cs`
- [ ] Migration file in `src/My.Api.Infrastructure/Persistence/Migrations/`

**Presentation Layer**:
- [ ] `src/My.Api.Presentation/Controllers/ProductsController.cs`

**Tests**:
- [ ] `tests/My.Api.Domain.UnitTests/Aggregates/Products/ProductTests.cs`
- [ ] `tests/My.Api.Application.UnitTests/UseCases/Products/*Tests.cs`
- [ ] `tests/My.Api.IntegrationTests/Products/ProductsControllerTests.cs`
