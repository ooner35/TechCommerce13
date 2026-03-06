using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TechCommerce.Domain.Entities;
using TechCommerce.Domain.Identity;

namespace TechCommerce.Persistence.Data;

public class AppDbContext
    : IdentityDbContext<AppUser>
{
    public AppDbContext(DbContextOptions options) : base(options) { }

    protected AppDbContext() { }

    public DbSet<Address> Addresses { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<Payment> Payments { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<TokenInfo> TokenInfos { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        builder.Entity<AppUser>().ToTable("Users", "auth");
        builder.Entity<IdentityRole>().ToTable("Roles", "auth");
        builder.Entity<IdentityUserRole<string>>().ToTable("UserRoles", "auth");
        builder.Entity<IdentityUserClaim<string>>().ToTable("UserClaims", "auth");
        builder.Entity<IdentityUserLogin<string>>().ToTable("UserLogins", "auth");
        builder.Entity<IdentityRoleClaim<string>>().ToTable("RoleClaims", "auth");
        builder.Entity<IdentityUserToken<string>>().ToTable("UserTokens", "auth");
    }
}
