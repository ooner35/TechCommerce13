using TechCommerce.Domain.Common;

namespace TechCommerce.Domain.Entities;

public class OrderItem
    : EntityBase
{
    public Guid OrderId { get; set; }
    public Guid ProductId { get; set; }
    public short Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice => Quantity * UnitPrice;

    public Order? Order { get; set; }
    public Product? Product { get; set; }
}