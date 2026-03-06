using TechCommerce.Domain.Entities;
using TechCommerce.Persistence.Common;
using TechCommerce.Persistence.Contracts;
using TechCommerce.Persistence.Data;

namespace TechCommerce.Persistence.Repositories;

public class TokenInfoRepository(AppDbContext context)
    : EFRepositoryBase<TokenInfo, AppDbContext>(context),
    ITokenInfoRepository
{
}
