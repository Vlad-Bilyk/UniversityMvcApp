using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Model.Entities;
using Services.Interfaces.Repository;

namespace Infrastructure.Repositories;

/// <summary>
/// Provides operations for managing students.
/// </summary>
public class StudentRepository : Repository<Student>, IStudentRepository
{
    public StudentRepository(AppDbContext db) : base(db)
    {
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<Student>> GetAllStudentsWithDetailsAsync(CancellationToken ct = default)
    {
        return await _dbSet.AsNoTracking()
            .Include(s => s.Group)
            .ThenInclude(g => g.Course)
            .OrderBy(s => s.Group.Course.Name)
            .ThenBy(s => s.Group.Name)
            .ThenBy(s => s.LastName)
            .ThenBy(s => s.FirstName)
            .ToListAsync(ct);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<Student>> GetStudentsByGroupAsync(Guid groupId, CancellationToken ct = default)
    {
        return await _dbSet.AsNoTracking()
            .Include(s => s.Group)
            .ThenInclude(g => g.Course)
            .Where(s => s.GroupId == groupId)
            .OrderBy(s => s.LastName)
            .ThenBy(s => s.FirstName)
            .ToListAsync(ct);
    }

    /// <inheritdoc/>
    public async Task<Student?> GetStudentWithDetails(Guid id, CancellationToken ct = default)
    {
        return await _dbSet.AsNoTracking()
            .Include(s => s.Group)
            .ThenInclude(g => g.Course)
            .FirstOrDefaultAsync(s => s.StudentId == id, ct);
    }
}
