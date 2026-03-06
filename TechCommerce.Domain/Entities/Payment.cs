using TechCommerce.Domain.Common;
using TechCommerce.Domain.Enums;

namespace TechCommerce.Domain.Entities;

public class Payment
    : EntityBase
{
    public Guid OrderId { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public DateTimeOffset Date { get; set; }
    public PaymentMethod Method { get; set; }
    public PaymentStatus Status { get; set; }

    public Order? Order { get; set; }
}
