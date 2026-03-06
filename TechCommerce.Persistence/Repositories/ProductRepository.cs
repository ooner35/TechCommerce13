using TechCommerce.Domain.Entities;
using TechCommerce.Persistence.Common;
using TechCommerce.Persistence.Contracts;
using TechCommerce.Persistence.Data;

namespace TechCommerce.Persistence.Repositories;

public class ProductRepository(AppDbContext context)
    : EFRepositoryBase<Product, AppDbContext>(context),
    IProductRepository
{
}
