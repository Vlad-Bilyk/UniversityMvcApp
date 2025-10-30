namespace Services.Interfaces.Repository;

/// <summary>
/// Generic repository interface for entity operations
/// </summary>
/// <typeparam name="T">Entity type</typeparam>
public interface IRepository<T> where T : class
{
    /// <summary>
    /// Gets all entities
    /// </summary>
    /// <returns>Collection of all entities</returns>
    Task<IReadOnlyList<T>> GetAllAsync();

    /// <summary>
    /// Gets an entity by its identifier
    /// </summary>
    /// <param name="id">Entity identifier</param>
    /// <returns>Entity if found, otherwise null</returns>
    Task<T?> GetByIdAsync(Guid id);

    /// <summary>
    /// Adds a new entity to the context
    /// </summary>
    /// <param name="entity">Entity to add</param>
    Task AddAsync(T entity);

    /// <summary>
    /// Updates an existing entity
    /// </summary>
    /// <param name="entity">Entity to update</param>
    void Update(T entity);

    /// <summary>
    /// Removes an entity from the context
    /// </summary>
    /// <param name="entity">Entity to remove</param>
    void Delete(T entity);
}
