using Microsoft.EntityFrameworkCore;
using TiffinService.DataEntities.Context;
using TiffinService.RepositoryLayer.Interfaces;

namespace TiffinService.RepositoryLayer.Repositories;

public class Repository<T> : IRepository<T> where T : class
{
    protected readonly TiffinDbContext Context;
    protected readonly DbSet<T> DbSet;

    public Repository(TiffinDbContext context)
    {
        Context = context;
        DbSet = context.Set<T>();
    }

    public virtual async Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await DbSet.FindAsync([id], cancellationToken);

    public virtual async Task AddAsync(T entity, CancellationToken cancellationToken = default)
        => await DbSet.AddAsync(entity, cancellationToken);

    public virtual async Task AddRangeAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default)
        => await DbSet.AddRangeAsync(entities, cancellationToken);

    public virtual void RemoveRange(IEnumerable<T> entities)
        => DbSet.RemoveRange(entities);
}
