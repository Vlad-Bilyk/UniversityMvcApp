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

    public GroupService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    /// <inheritdoc/>
    public async Task<Group?> GetGroupByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _unitOfWork.Groups.GetByIdAsync(id, ct);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<Group>> GetAllGroupsAsync(CancellationToken ct = default)
    {
        return await _unitOfWork.Groups.GetAllGroupsWithDetailsAsync(ct);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<Group>> GetGroupsByCourseAsync(Guid courseId, CancellationToken ct = default)
    {
        return await _unitOfWork.Groups.GetGroupsByCourseAsync(courseId, ct);
    }

    /// <inheritdoc/>
    public async Task<Group> CreateGroupAsync(string name, Guid courseId, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Group name is required", nameof(name));
        }

        _ = await _unitOfWork.Courses.GetByIdAsync(courseId, ct)
            ?? throw new ArgumentException("Course not found", nameof(courseId));

        var group = new Group
        {
            GroupId = Guid.NewGuid(),
            Name = name.Trim(),
            CourseId = courseId,
        };

        await _unitOfWork.Groups.AddAsync(group, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return group;
    }

    /// <inheritdoc/>
    public async Task<bool> UpdateGroupAsync(Guid id, string name, CancellationToken ct = default)
    {
        if (string.IsNullOrEmpty(name))
        {
            return false;
        }

        var group = await _unitOfWork.Groups.GetByIdAsync(id, ct);
        if (group is null)
        {
            return false;
        }

        group.Name = name.Trim();
        _unitOfWork.Groups.Update(group);
        await _unitOfWork.SaveChangesAsync(ct);

        return true;
    }

    /// <inheritdoc/>
    public async Task<DeleteResult> DeleteGroupAsync(Guid id, CancellationToken ct = default)
    {
        var group = await _unitOfWork.Groups.GetGroupWithStudentsAsync(id, ct);
        if (group is null)
        {
            return new(false, "Group not found");
        }

        if (group.Students.Count > 0)
        {
            return new(false, "Cannot delete group with groups. Please remove all related students first.");
        }

        _unitOfWork.Groups.Delete(group);
        await _unitOfWork.SaveChangesAsync(ct);

        return new(true, null);
    }
}
