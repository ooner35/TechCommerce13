using TechCommerce.Domain.Common;
using TechCommerce.Domain.Identity;

namespace TechCommerce.Domain.Entities;

public class Address
    : EntityBase
{
    public string UserId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Detail { get; set; } = string.Empty;
    public string Street { get; set; } = string.Empty;
    public string SubDistrict { get; set; } = string.Empty;
    public string District { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = "Türkiye";
    public string PostalCode { get; set; } = string.Empty;

    public AppUser? User { get; set; }

    public ICollection<Order> BillingOrders { get; set; } = [];
    public ICollection<Order> ShippingOrders { get; set; } = [];

}
