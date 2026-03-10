using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderManagement.Domain.Entities;

namespace OrderManagement.Infrastructure.Persistence.Configurations;

public class CustomerProfileConfiguration : IEntityTypeConfiguration<CustomerProfile>
{
    public void Configure(EntityTypeBuilder<CustomerProfile> builder)
    {
        builder.ToTable("CustomerProfiles");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Address)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(p => p.PhoneNumber)
            .IsRequired()
            .HasMaxLength(30);

        // Unique constraint — enforces the one-to-one relationship at the DB level
        builder.HasIndex(p => p.CustomerId)
            .IsUnique()
            .HasDatabaseName("IX_CustomerProfiles_CustomerId");
    }
}
