using TechCommerce.Domain.Common;
using TechCommerce.Domain.Enums;
using TechCommerce.Domain.Identity;

namespace TechCommerce.Domain.Entities;

public class Order
    : EntityBase
{
    public string UserId { get; set; } = string.Empty;
    public DateTimeOffset Date { get; set; }
    public Guid BillingAddressId { get; set; }
    public Guid ShippingAddressId { get; set; }
    public decimal Amount { get; set; }
    public OrderStatus Status { get; set; }

    public AppUser? User { get; set; }
    public Payment? Payment { get; set; }
    public Address? BillingAddress { get; set; }
    public Address? ShippingAddress { get; set; }
    public ICollection<OrderItem> Items { get; set; } = [];
}
