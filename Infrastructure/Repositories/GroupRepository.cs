using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Model.Entities;
using Services.Interfaces.Repository;

namespace Infrastructure.Repositories;

/// <summary>
/// Provides operations for managing groups.
/// </summary>
public class GroupRepository : Repository<Group>, IGroupRepository
{
    public GroupRepository(AppDbContext db) : base(db)
    {
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<Group>> GetAllGroupsWithDetailsAsync(CancellationToken ct = default)
    {
        return await _dbSet.AsNoTracking()
            .Include(g => g.Course)
            .Include(g => g.Students)
            .OrderBy(g => g.Course.Name)
            .ThenBy(g => g.Name)
            .ToListAsync(ct);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<Group>> GetGroupsByCourseAsync(Guid courseId, CancellationToken ct = default)
    {
        return await _dbSet.AsNoTracking()
            .Include(g => g.Course)
            .Include(g => g.Students)
            .Where(g => g.CourseId == courseId)
            .OrderBy(g => g.Name)
            .ToListAsync(ct);
    }

    /// <inheritdoc/>
    public async Task<Group?> GetGroupWithDetailsAsync(Guid id, CancellationToken ct = default)
    {
        return await _dbSet.AsNoTracking()
            .Include(g => g.Course)
            .Include(g => g.Students)
            .FirstOrDefaultAsync(g => g.GroupId == id, ct);
    }

    /// <inheritdoc/>
    public async Task<Group?> GetGroupWithStudentsAsync(Guid id, CancellationToken ct = default)
    {
        return await _dbSet.AsNoTracking()
            .Include(g => g.Students)
            .Include(g => g.Course)
            .FirstOrDefaultAsync(g => g.GroupId == id, ct);
    }
}
