using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechCommerce.Domain.Entities;

namespace TechCommerce.Persistence.Configurations;

public class TokenInfoConfiguration
    : IEntityTypeConfiguration<TokenInfo>
{
    public void Configure(EntityTypeBuilder<TokenInfo> builder)
    {
        builder.ToTable("TokenInfos", "app");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.IsActive)
            .IsRequired();
        builder.Property(x => x.CreatedAt)
            .IsRequired();
        builder.HasQueryFilter(x => x.IsActive);

        builder.Property(x => x.Username)
            .IsRequired()
            .HasMaxLength(128);

        builder.Property(x => x.RefreshToken)
            .IsRequired()
            .HasMaxLength(512);

        builder.Property(x => x.ExpiredAt)
            .IsRequired();
    }
}
