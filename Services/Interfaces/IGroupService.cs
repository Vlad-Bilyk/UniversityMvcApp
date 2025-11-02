using Model.DTOs;
using Model.Entities;

namespace Services.Interfaces;

/// <summary>
/// Service for group operations
/// </summary>
public interface IGroupService
{
    /// <summary>
    /// Gets group by identifier
    /// </summary>
    Task<Group?> GetGroupByIdAsync(Guid id, CancellationToken ct = default);

    /// <summary>
    /// Gets all groups
    /// </summary>
    Task<IReadOnlyList<Group>> GetAllGroupsAsync(CancellationToken ct = default);

    /// <summary>
    /// Gets all groups for a specific course
    /// </summary>
    Task<IReadOnlyList<Group>> GetGroupsByCourseAsync(Guid courseId, CancellationToken ct = default);

    /// <summary>
    /// Creates group
    /// </summary>
    Task<Group> CreateGroupAsync(string name, Guid courseId, CancellationToken ct = default);

    /// <summary>
    /// Updates group
    /// </summary>
    Task<bool> UpdateGroupAsync(Guid id, string name, CancellationToken ct = default);

    /// <summary>
    /// Deletes a group if it has no students
    /// </summary>
    /// <returns>A <see cref="DeleteResult"/> indicating success or error details</returns>
    Task<DeleteResult> DeleteGroupAsync(Guid id, CancellationToken ct = default);
}
