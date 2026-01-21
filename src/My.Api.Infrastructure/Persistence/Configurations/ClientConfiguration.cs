using My.Api.Domain.Aggregates.Clients;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace My.Api.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core configuration for Client entity.
/// </summary>
public class ClientConfiguration : IEntityTypeConfiguration<Client>
{
    public void Configure(EntityTypeBuilder<Client> builder)
    {
        builder.ToTable("Clients");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(c => c.ClientIdentifier)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(c => c.Description)
            .HasMaxLength(500);

        builder.HasIndex(c => c.ClientIdentifier)
            .IsUnique();

        builder.HasIndex(c => c.Name);

        // Query filter for soft delete
        builder.HasQueryFilter(c => !c.IsDeleted);
    }
}
