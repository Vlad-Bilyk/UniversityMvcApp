using Model.DTOs;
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

    /// <summary>
    /// Creates course
    /// </summary>
    Task<Course> CreateCourseAsync(CourseUpsertDto upsertDto, CancellationToken ct = default);

    /// <summary>
    /// Updates course
    /// </summary>
    Task<bool> UpdateCourseAsync(Guid id, CourseUpsertDto upsertDto, CancellationToken ct = default);

    /// <summary>
    /// Deletes a course if it has no groups
    /// </summary>
    /// <returns>A <see cref="DeleteResult"/> indicating success or error details</returns>
    Task<DeleteResult> DeleteCourseAsync(Guid id, CancellationToken ct = default);
}
