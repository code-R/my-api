# Data Model: Product CRUD API

**Feature**: 001-product-crud-api
**Date**: 2026-01-21

## Entities

### Product (Aggregate Root)

The Product entity represents an item in the product catalog. It follows DDD principles with encapsulated state and controlled mutations.

#### Properties

| Property | Type | Constraints | Description |
|----------|------|-------------|-------------|
| Id | int | Auto-generated, PK | Unique identifier |
| Name | string | Required, max 200 chars | Human-readable product name |
| Description | string? | Optional, max 2000 chars | Detailed product description |
| Price | decimal | Required, >= 0, precision(18,2) | Product price in system currency |
| CreatedAt | DateTimeOffset | Auto-set | Timestamp when product was created |
| CreatedBy | string? | Auto-set | User who created the product |
| ModifiedAt | DateTimeOffset? | Auto-set | Timestamp of last modification |
| ModifiedBy | string? | Auto-set | User who last modified the product |

#### Interfaces

```text
Product : IAggregateRoot, IEntity<int>, IAuditable
```

#### Factory Method

```csharp
public static Product Create(string name, decimal price, string? description = null)
```

Creates a new Product with validated initial state. Price must be non-negative.

#### Mutation Methods

| Method | Parameters | Description |
|--------|------------|-------------|
| UpdateName | string name | Updates the product name (required, non-empty) |
| UpdateDescription | string? description | Updates the product description (nullable) |
| UpdatePrice | decimal price | Updates the product price (must be >= 0) |

#### Validation Rules (Domain)

- Name cannot be null, empty, or whitespace
- Price cannot be negative
- Description has no domain constraints (optional field)

## Database Schema

### Products Table

```sql
CREATE TABLE [dbo].[Products] (
    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Name] NVARCHAR(200) NOT NULL,
    [Description] NVARCHAR(2000) NULL,
    [Price] DECIMAL(18,2) NOT NULL,
    [CreatedAt] DATETIMEOFFSET NOT NULL,
    [CreatedBy] NVARCHAR(256) NULL,
    [ModifiedAt] DATETIMEOFFSET NULL,
    [ModifiedBy] NVARCHAR(256) NULL
);

-- Indexes
CREATE INDEX [IX_Products_Name] ON [dbo].[Products] ([Name]);
```

### EF Core Configuration

```csharp
public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(p => p.Description)
            .HasMaxLength(2000);

        builder.Property(p => p.Price)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.HasIndex(p => p.Name);
    }
}
```

## DTOs

### ProductDto (Query Response)

| Property | Type | Description |
|----------|------|-------------|
| Id | int | Product identifier |
| Name | string | Product name |
| Description | string? | Product description |
| Price | decimal | Product price |
| CreatedAt | DateTimeOffset | Creation timestamp |
| ModifiedAt | DateTimeOffset? | Last modification timestamp |

### CreateProductCommand (Input)

| Property | Type | Validation |
|----------|------|------------|
| Name | string | Required, max 200 chars |
| Description | string? | Optional, max 2000 chars |
| Price | decimal | Required, >= 0 |

### UpdateProductCommand (Input)

| Property | Type | Validation |
|----------|------|------------|
| Id | int | Required (from route) |
| Name | string | Required, max 200 chars |
| Description | string? | Optional, max 2000 chars |
| Price | decimal | Required, >= 0 |

## Relationships

The Product entity is a standalone aggregate with no relationships to other entities in this initial implementation.

**Future Considerations**:
- Category relationship (many-to-one)
- ProductVariant relationship (one-to-many)
- ProductImage relationship (one-to-many)

## State Diagram

```text
[New] --Create()--> [Active] --Delete()--> [Deleted]
                        |
                        +--Update()-->[Active]
```

Products have a simple lifecycle: they are created, can be updated any number of times, and can be deleted (hard delete).
