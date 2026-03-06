using Microsoft.EntityFrameworkCore;

namespace TechCommerce.Persistence.Paging;

public static class PaginateExtensions
{
    public static async Task<Paginate<TEntity>> ToPaginateAsync<TEntity>(
        this IQueryable<TEntity> source,
        int index,
        int size,
        CancellationToken cancellationToken = default
    )
    {
        int count = await source.CountAsync(cancellationToken);

        ICollection<TEntity> items = await source
                                           .Skip(index * size)
                                           .Take(size)
                                           .ToListAsync(cancellationToken);

        Paginate<TEntity> list = new() 
        {
            Index = index,
            Size = size,
            Count = count,
            Items = items,
            Pages = (int)Math.Ceiling(count / (double)size)
        };

        return list;
    }
}
