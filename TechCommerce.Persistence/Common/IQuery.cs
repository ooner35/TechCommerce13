namespace TechCommerce.Persistence.Common;

public interface IQuery<TEntity>
{
    IQueryable<TEntity> Query();
}
