using TechCommerce.Domain.Entities;
using TechCommerce.Persistence.Common;

namespace TechCommerce.Persistence.Contracts;

public interface IPaymentRepository
    : IRepository<Payment>
{
}
