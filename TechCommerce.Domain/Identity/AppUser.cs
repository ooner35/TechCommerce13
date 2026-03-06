using Microsoft.AspNetCore.Identity;
using TechCommerce.Domain.Entities;

namespace TechCommerce.Domain.Identity;

public class AppUser 
    : IdentityUser
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateOnly DateOfBirth { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = TimeProvider.System.GetLocalNow();

    public ICollection<Address> Addresses { get; set; } = [];
    public ICollection<Order> Orders { get; set; } = [];
}
