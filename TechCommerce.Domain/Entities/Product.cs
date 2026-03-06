using TechCommerce.Domain.Common;

namespace TechCommerce.Domain.Entities;

public class Product
    : EntityBase
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Guid CategoryId { get; set; }
    public decimal Price { get; set; }
    public short StockQuantity { get; set; }
    public string ImageUrl { get; set; } = string.Empty;

    public Category? Category { get; set; }
    public ICollection<OrderItem> OrderItems { get; set; } = [];
}