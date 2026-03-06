using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechCommerce.Domain.Entities;

namespace TechCommerce.Persistence.Configurations;

public class AddressConfiguration
    : IEntityTypeConfiguration<Address>
{
    public void Configure(EntityTypeBuilder<Address> builder)
    {
        builder.ToTable("Addresses", "app");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.IsActive)
            .IsRequired();
        builder.Property(x => x.CreatedAt)
            .IsRequired();
        builder.HasQueryFilter(x => x.IsActive);

        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(128);

        builder.Property(x => x.Detail)
            .IsRequired()
            .HasMaxLength(512);

        builder.Property(x => x.Street)
            .IsRequired()
            .HasMaxLength(128);

        builder.Property(x => x.SubDistrict)
            .IsRequired()
            .HasMaxLength(128);

        builder.Property(x => x.District)
            .IsRequired()
            .HasMaxLength(128);

        builder.Property(x => x.City)
           .IsRequired()
           .HasMaxLength(128);

        builder.Property(x => x.Country)
           .IsRequired()
           .HasMaxLength(256);

        builder.Property(x => x.PostalCode)
           .IsRequired()
           .HasMaxLength(10);

        builder.HasOne(a => a.User)
            .WithMany(u => u.Addresses)
            .HasForeignKey(a => a.UserId);
    }
}
