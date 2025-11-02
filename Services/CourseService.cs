using Model.Entities;
using Services.Interfaces;
using Services.Interfaces.Repository;

namespace Services;

/// <summary>
/// Implementation of course service
/// </summary>
public class CourseService : ICourseService
{
    private readonly IUnitOfWork _unitOfWork;

    public CourseService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<Course>> GetAllCoursesAsync(CancellationToken ct = default)
    {
        return await _unitOfWork.Courses.GetAllCoursesWithGroupsAsync(ct);
    }

    /// <inheritdoc/>
    public async Task<Course?> GetCourseByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _unitOfWork.Courses.GetByIdAsync(id, ct);
    }
}
