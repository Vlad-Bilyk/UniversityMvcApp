using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Model.Entities;
using Services.Interfaces.Repository;

namespace Infrastructure.Repositories;

/// <summary>
/// Provides operations for managing courses.
/// </summary>
public class CourseRepository : Repository<Course>, ICourseRepository
{
    public CourseRepository(AppDbContext db) : base(db)
    {
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<Course>> GetAllCoursesWithGroupsAsync(CancellationToken ct = default)
    {
        return await _dbSet.AsNoTracking()
            .Include(c => c.Groups)
            .OrderBy(c => c.Name)
            .ToListAsync(ct);
    }

    /// <inheritdoc/>
    public async Task<Course?> GetCourseWithGroupsAsync(Guid id, CancellationToken ct = default)
    {
        return await _dbSet.AsNoTracking()
            .Include(c => c.Groups)
            .FirstOrDefaultAsync(c => c.CourseId == id, ct);
    }
}
