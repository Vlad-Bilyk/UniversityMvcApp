using Model.Entities;

namespace Services.Interfaces.Repository;

/// <summary>
/// Provides operations for managing courses.
/// </summary>
public interface ICourseRepository : IRepository<Course>
{
    /// <summary>
    /// Gets a course with its groups
    /// </summary>
    Task<Course?> GetCourseWithGroupsAsync(Guid id, CancellationToken ct = default);

    /// <summary>
    /// Gets courses with its groups
    /// </summary>
    Task<IReadOnlyList<Course>> GetAllCoursesWithGroupsAsync(CancellationToken ct = default);
}
