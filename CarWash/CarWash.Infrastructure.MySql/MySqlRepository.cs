using System.Linq.Expressions;
using CarWash.Domain;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;

namespace CarWash.Infrastructure.MySql;

/// <summary>Читает и сохраняет записи в MySQL.</summary>
public sealed class MySqlRepository<TEntity>(CarWashDbContext context) : IRepository<TEntity>
    where TEntity : class, IEntity
{
    public async Task<IReadOnlyList<TEntity>> ListAsync(
        Expression<Func<TEntity, bool>>? filter,
        CancellationToken cancellationToken)
    {
        var query = context.Set<TEntity>().AsNoTracking();
        if (filter is not null)
        {
            query = query.Where(filter);
        }

        return await query.OrderBy(entity => entity.Id).ToListAsync(cancellationToken);
    }

    public Task<TEntity?> FindAsync(int id, CancellationToken cancellationToken)
    {
        return context.Set<TEntity>().AsNoTracking().SingleOrDefaultAsync(entity => entity.Id == id, cancellationToken);
    }

    public async Task<TEntity> AddAsync(TEntity entity, CancellationToken cancellationToken)
    {
        context.Set<TEntity>().Add(entity);
        await SaveAsync(cancellationToken);
        return entity;
    }

    public async Task<TEntity?> UpdateAsync(TEntity entity, CancellationToken cancellationToken)
    {
        context.Set<TEntity>().Update(entity);
        try
        {
            await SaveAsync(cancellationToken);
            return entity;
        }
        catch (DbUpdateConcurrencyException)
        {
            return null;
        }
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var entity = await context.Set<TEntity>().FindAsync([id], cancellationToken);
        if (entity is null)
        {
            return false;
        }

        context.Set<TEntity>().Remove(entity);
        try
        {
            await SaveAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            return false;
        }
    }

    private async Task SaveAsync(CancellationToken cancellationToken)
    {
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException error) when (error.InnerException is MySqlException { Number: 1062 or 1451 or 1452 })
        {
            throw new ResourceConflictException("Нарушена уникальность записи или связь с другой записью.", error);
        }
    }
}
