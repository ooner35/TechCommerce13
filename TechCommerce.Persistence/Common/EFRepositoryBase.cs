using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;
using TechCommerce.Domain.Common;
using TechCommerce.Persistence.Paging;

namespace TechCommerce.Persistence.Common;

public class EFRepositoryBase<TEntity, TContext>(TContext context)
    : IRepository<TEntity>
    where TEntity : EntityBase
    where TContext : DbContext
{
    public IQueryable<TEntity> Query() => context.Set<TEntity>();

    public async Task<TEntity> AddAsync(TEntity entity)
    {
        await context.AddAsync(entity);
        await context.SaveChangesAsync();

        return entity;
    }

    public async Task<ICollection<TEntity>> AddRangeAsync(ICollection<TEntity> entities)
    {
        await context.AddRangeAsync(entities);
        await context.SaveChangesAsync();

        return entities;
    }

    public async Task<TEntity> UpdateAsync(TEntity entity)
    {
        entity.ModifiedAt = TimeProvider.System.GetLocalNow();

        context.Update(entity);
        await context.SaveChangesAsync();

        return entity;
    }

    public async Task<ICollection<TEntity>> UpdateRangeAsync(ICollection<TEntity> entities)
    {
        foreach (TEntity entity in entities)
            entity.ModifiedAt = TimeProvider.System.GetLocalNow();

        context.UpdateRange(entities);
        await context.SaveChangesAsync();

        return entities;
    }

    public async Task<TEntity> DeleteAsync(TEntity entity)
    {
        entity.DeletedAt = TimeProvider.System.GetLocalNow();
        entity.IsActive = false;

        context.Update(entity);
        await context.SaveChangesAsync();

        return entity;
    }

    public async Task<ICollection<TEntity>> DeleteRangeAsync(ICollection<TEntity> entities)
    {
        foreach (TEntity entity in entities)
        {
            entity.DeletedAt = TimeProvider.System.GetLocalNow();
            entity.IsActive = false;
        }

        context.UpdateRange(entities);
        await context.SaveChangesAsync();

        return entities;
    }

    public async Task<bool> AnyAsync(
        Expression<Func<TEntity, bool>>? predicate = null,
        bool withDeleted = false,
        bool enableTracking = false,
        CancellationToken cancellationToken = default
    )
    {
        IQueryable<TEntity> query = Query();

        if (!enableTracking)
            query = query.AsNoTracking();
        if (withDeleted)
            query = query.IgnoreQueryFilters();
        if (predicate is not null)
            query = query.Where(predicate);

        return await query.AnyAsync(cancellationToken);
    }

    public async Task<TEntity?> GetAsync(
        Expression<Func<TEntity, bool>> predicate,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = false,
        CancellationToken cancellationToken = default
    )
    {
        IQueryable<TEntity> query = Query();

        if (!enableTracking)
            query = query.AsNoTracking();
        if (include is not null)
            query = include(query);
        if (withDeleted)
            query = query.IgnoreQueryFilters();

        return await query.SingleOrDefaultAsync(predicate, cancellationToken);
    }

    public async Task<IEnumerable<TEntity>> GetListAsync(
        Expression<Func<TEntity, bool>>? predicate = null,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = false,
        CancellationToken cancellationToken = default
    )
    {
        IQueryable<TEntity> query = Query();

        if (!enableTracking)
            query = query.AsNoTracking();
        if (include is not null)
            query = include(query);
        if (withDeleted)
            query = query.IgnoreQueryFilters();
        if (predicate is not null)
            query = query.Where(predicate);
        if (orderBy is not null)
            return await orderBy(query).ToListAsync(cancellationToken);

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<Paginate<TEntity>> GetPagedAsync(
        Expression<Func<TEntity, bool>>? predicate = null, 
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null, 
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>>? include = null, 
        int index = 0, 
        int size = 10, 
        bool withDeleted = false, 
        bool enableTracking = false, 
        CancellationToken cancellationToken = default
    )
    {
        IQueryable<TEntity> query = Query();

        if (!enableTracking)
            query = query.AsNoTracking();
        if (include is not null)
            query = include(query);
        if (withDeleted)
            query = query.IgnoreQueryFilters();
        if (predicate is not null)
            query = query.Where(predicate);
        if (orderBy is not null)
            return await orderBy(query).ToPaginateAsync(index, size, cancellationToken);

        return await query.ToPaginateAsync(index, size, cancellationToken);
    }
}
