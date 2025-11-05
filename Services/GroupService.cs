using Microsoft.Extensions.Logging;
using Model.DTOs;
using Model.Entities;
using Services.Interfaces;
using Services.Interfaces.Repository;

namespace Services;

/// <summary>
/// Implementation of group service
/// </summary>
public class GroupService : IGroupService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<GroupService> _logger;

    public GroupService(IUnitOfWork unitOfWork, ILogger<GroupService> logger)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc/>
    public async Task<Group?> GetGroupByIdAsync(Guid id, CancellationToken ct = default)
    {
        var group = await _unitOfWork.Groups.GetByIdAsync(id, ct);
        if (group is null)
        {
            _logger.LogWarning("GetGroupByIdAsync: Group with ID {GroupId} not found", id);
            return null;
        }

        return group;
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<Group>> GetAllGroupsAsync(CancellationToken ct = default)
    {
        return await _unitOfWork.Groups.GetAllGroupsWithDetailsAsync(ct);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<Group>> GetGroupsByCourseAsync(Guid courseId, CancellationToken ct = default)
    {
        var course = await _unitOfWork.Courses.GetByIdAsync(courseId, ct);
        if (course is null)
        {
            _logger.LogWarning("GetGroupsByCourseAsync: Course with ID {CourseId} not found", courseId);
            throw new ArgumentException("Course not found", nameof(courseId));
        }

        return await _unitOfWork.Groups.GetGroupsByCourseAsync(courseId, ct);
    }

    /// <inheritdoc/>
    public async Task<Group> CreateGroupAsync(string name, Guid courseId, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            _logger.LogWarning("CreateGroupAsync: Missing group name");
            throw new ArgumentException("Group name is required", nameof(name));
        }

        var course = await _unitOfWork.Courses.GetByIdAsync(courseId, ct);
        if (course is null)
        {
            _logger.LogWarning("CreateGroupAsync: Course with ID {CourseId} not found", courseId);
            throw new ArgumentException("Course not found", nameof(courseId));
        }

        var group = new Group
        {
            GroupId = Guid.NewGuid(),
            Name = name.Trim(),
            CourseId = courseId,
        };

        try
        {
            await _unitOfWork.Groups.AddAsync(group, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            _logger.LogInformation("CreateGroupAsync: Group {GroupId} ({Name}) successfully created for course {CourseId}",
               group.GroupId, group.Name, courseId);
            return group;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "CreateGroupAsync: Failed to persist group {GroupId} ({Name}) for course {CourseId}",
               group.GroupId, group.Name, courseId);
            throw;
        }
    }

    /// <inheritdoc/>
    public async Task<bool> UpdateGroupAsync(Guid id, string name, CancellationToken ct = default)
    {
        if (string.IsNullOrEmpty(name))
        {
            _logger.LogWarning("UpdateGroupAsync: Validation failed for group {GroupId}", id);
            return false;
        }

        var group = await _unitOfWork.Groups.GetByIdAsync(id, ct);
        if (group is null)
        {
            _logger.LogWarning("UpdateGroupAsync: Group with ID {GroupId} not found", id);
            return false;
        }

        group.Name = name.Trim();

        try
        {
            _unitOfWork.Groups.Update(group);
            await _unitOfWork.SaveChangesAsync(ct);

            _logger.LogInformation("UpdateGroupAsync: Group {GroupId} successfully updated", id);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "UpdateGroupAsync: Failed to update group {GroupId}", id);
            throw;
        }
    }

    /// <inheritdoc/>
    public async Task<DeleteResult> DeleteGroupAsync(Guid id, CancellationToken ct = default)
    {
        var group = await _unitOfWork.Groups.GetGroupWithStudentsAsync(id, ct);
        if (group is null)
        {
            _logger.LogWarning("DeleteGroupAsync: Group with ID {GroupId} not found", id);
            return new(false, "Group not found");
        }

        if (group.Students.Count > 0)
        {
            _logger.LogWarning("DeleteGroupAsync: Cannot delete group {GroupId} because it has {StudentCount} students",
                id, group.Students.Count);
            return new(false, "Cannot delete group with students. Please remove all related students first.");
        }

        try
        {
            _unitOfWork.Groups.Delete(group);
            await _unitOfWork.SaveChangesAsync(ct);

            _logger.LogInformation("DeleteGroupAsync: Group {GroupId} successfully deleted", id);
            return new(true, null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "DeleteGroupAsync: Failed to delete group {GroupId}", id);
            throw;
        }
    }
}
