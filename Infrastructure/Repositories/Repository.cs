using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Services.Interfaces.Repository;

namespace Infrastructure.Repositories;

/// <summary>
/// Base repository implementation
/// </summary>
/// <typeparam name="T">Entity type</typeparam>
public class Repository<T> : IRepository<T> where T : class
{
    protected readonly AppDbContext _db;
    protected readonly DbSet<T> _dbSet;

    /// <inheritdoc/>
    public Repository(AppDbContext db)
    {
        _db = db ?? throw new ArgumentNullException(nameof(db));
        _dbSet = db.Set<T>();
    }

    /// <inheritdoc/>
    public virtual async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken ct = default)
    {
        return await _dbSet.AsNoTracking().ToListAsync(ct);
    }

    /// <inheritdoc/>
    public virtual async Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _dbSet.FindAsync([id], ct);
    }

    /// <inheritdoc/>
    public virtual async Task AddAsync(T entity, CancellationToken ct = default)
    {
        await _dbSet.AddAsync(entity, ct);
    }

    /// <inheritdoc/>
    public virtual void Update(T entity)
    {
        _dbSet.Update(entity);
    }

    /// <inheritdoc/>
    public virtual void Delete(T entity)
    {
        _dbSet.Remove(entity);
    }
}
