using Model.Entities;

namespace Services.Interfaces.Repository;

/// <summary>
/// Provides operations for managing students.
/// </summary>
public interface IStudentRepository : IRepository<Student>
{
    /// <summary>
    /// Gets all students in a specific group
    /// </summary>
    Task<IReadOnlyList<Student>> GetStudentsByGroupAsync(Guid groupId, CancellationToken ct = default);

    /// <summary>
    /// Gets all students with group and course details
    /// </summary>
    Task<IReadOnlyList<Student>> GetAllStudentsWithDetailsAsync(CancellationToken ct = default);

    /// <summary>
    /// Gets a student with group and course details
    /// </summary>
    Task<Student?> GetStudentWithDetails(Guid id, CancellationToken ct = default);
}
