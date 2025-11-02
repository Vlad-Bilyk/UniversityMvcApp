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
    public async Task<bool> DeleteGroupAsync(Guid id, CancellationToken ct = default)
    {
        var group = await _unitOfWork.Groups.GetGroupWithStudentsAsync(id, ct);
        if (group is null)
        {
            return false;
        }

        if (group.Students.Count > 0)
        {
            return false;
        }

        _unitOfWork.Groups.Delete(group);
        await _unitOfWork.SaveChangesAsync(ct);

        return true;
    }
}
