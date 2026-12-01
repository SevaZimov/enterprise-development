using System.Linq.Expressions;

namespace CarWash.Domain;

/// <summary>Хранилище сущностей.</summary>
public interface IRepository<TEntity> where TEntity : class, IEntity
{
    /// <summary>Возвращает записи, подходящие под фильтр.</summary>
    public Task<IReadOnlyList<TEntity>> ListAsync(
        Expression<Func<TEntity, bool>>? filter,
        CancellationToken cancellationToken);

    /// <summary>Возвращает null, если записи нет.</summary>
    public Task<TEntity?> FindAsync(int id, CancellationToken cancellationToken);

    /// <summary>Добавляет запись и выдаёт ей ID.</summary>
    public Task<TEntity> AddAsync(TEntity entity, CancellationToken cancellationToken);

    /// <summary>Обновляет запись и возвращает null, если она исчезла.</summary>
    public Task<TEntity?> UpdateAsync(TEntity entity, CancellationToken cancellationToken);

    /// <summary>Возвращает false, если запись уже удалена.</summary>
    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}
