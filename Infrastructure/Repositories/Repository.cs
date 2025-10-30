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

    /// <inheritdoc/>
    public Repository(AppDbContext db)
    {
        _db = db ?? throw new ArgumentNullException(nameof(db));
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<T>> GetAllAsync()
    {
        return await _db.Set<T>().AsNoTracking().ToListAsync();
    }

    /// <inheritdoc/>
    public async Task<T?> GetByIdAsync(Guid id)
    {
        return await _db.Set<T>().FindAsync(id);
    }

    /// <inheritdoc/>
    public async Task AddAsync(T entity)
    {
        await _db.Set<T>().AddAsync(entity);
    }

    /// <inheritdoc/>
    public void Update(T entity)
    {
        _db.Set<T>().Update(entity);
    }

    /// <inheritdoc/>
    public void Delete(T entity)
    {
        _db.Set<T>().Remove(entity);
    }
}
