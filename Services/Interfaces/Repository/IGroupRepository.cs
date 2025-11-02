using Model.Entities;

namespace Services.Interfaces.Repository;

/// <summary>
/// Provides operations for managing groups.
/// </summary>
public interface IGroupRepository : IRepository<Group>
{

    /// <summary>
    /// Gets all groups with course and student details
    /// </summary>
    Task<IReadOnlyList<Group>> GetAllGroupsWithDetailsAsync(CancellationToken ct = default);

    /// <summary>
    /// Gets all groups for a specific course
    /// </summary>
    Task<IReadOnlyList<Group>> GetGroupsByCourseAsync(Guid courseId, CancellationToken ct = default);

    /// <summary>
    /// Gets a group with its students
    /// </summary>
    Task<Group?> GetGroupWithStudentsAsync(Guid id, CancellationToken ct = default);

    /// <summary>
    /// Gets a group with course and student details
    /// </summary>
    Task<Group?> GetGroupWithDetailsAsync(Guid id, CancellationToken ct = default);
}
