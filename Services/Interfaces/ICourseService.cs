using Model.Entities;

namespace Services.Interfaces;

/// <summary>
/// Service for course operations
/// </summary>
public interface ICourseService
{
    /// <summary>
    /// Gets course by id
    /// </summary>
    Task<Course?> GetCourseByIdAsync(Guid id, CancellationToken ct = default);

    /// <summary>
    /// Gets all courses
    /// </summary>
    Task<IReadOnlyList<Course>> GetAllCoursesAsync(CancellationToken ct = default);
}
