using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechCommerce.Domain.Entities;
using TechCommerce.Domain.Enums;

namespace TechCommerce.Persistence.Configurations;

public class PaymentConfiguration
    : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ToTable("Payments", "app");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.IsActive)
            .IsRequired();
        builder.Property(x => x.CreatedAt)
            .IsRequired();
        builder.HasQueryFilter(x => x.IsActive);

        builder.Property(x => x.Amount)
            .IsRequired()
            .HasColumnType("money");

        builder.Property(x => x.Currency)
            .IsRequired()
            .HasMaxLength(3);

        builder.Property(x => x.Date)
            .IsRequired();

        builder.Property(x => x.Method)
            .HasConversion(
            x => x.ToString(),
            x => Enum.Parse<PaymentMethod>(x)
            );

        builder.Property(x => x.Status)
            .HasConversion(
            x => x.ToString(),
            x => Enum.Parse<PaymentStatus>(x)
            );

        builder.HasOne(p => p.Order)
            .WithOne(o => o.Payment)
            .HasForeignKey<Payment>(p => p.OrderId);
    }
}
