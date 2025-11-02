using Model.DTOs;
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

    /// <inheritdoc/>
    public async Task<Course> CreateCourseAsync(CourseUpsertDto upsertDto, CancellationToken ct = default)
    {
        if (string.IsNullOrEmpty(upsertDto.Name))
        {
            throw new ArgumentException("Course name is required");
        }

        if (string.IsNullOrEmpty(upsertDto.Description))
        {
            throw new ArgumentException("Course description is required");
        }

        var course = new Course
        {
            CourseId = Guid.NewGuid(),
            Name = upsertDto.Name.Trim(),
            Description = upsertDto.Description.Trim(),
        };

        await _unitOfWork.Courses.AddAsync(course, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return course;
    }

    /// <inheritdoc/>
    public async Task<bool> UpdateCourseAsync(Guid id, CourseUpsertDto upsertDto, CancellationToken ct = default)
    {
        if (string.IsNullOrEmpty(upsertDto.Name) || string.IsNullOrEmpty(upsertDto.Description))
        {
            return false;
        }

        var course = await _unitOfWork.Courses.GetByIdAsync(id, ct);
        if (course is null)
        {
            return false;
        }

        course.Name = upsertDto.Name.Trim();
        course.Description = upsertDto.Description.Trim();

        _unitOfWork.Courses.Update(course);
        await _unitOfWork.SaveChangesAsync(ct);

        return true;
    }

    /// <inheritdoc/>
    public async Task<DeleteResult> DeleteCourseAsync(Guid id, CancellationToken ct = default)
    {
        var course = await _unitOfWork.Courses.GetCourseWithGroupsAsync(id, ct);

        if (course is null)
        {
            return new(false, "Course not found");
        }

        if (course.Groups.Count > 0)
        {
            return new(false, "Cannot delete course with groups. Please remove all related groups first.");
        }

        _unitOfWork.Courses.Delete(course);
        await _unitOfWork.SaveChangesAsync(ct);

        return new(true, null);
    }
}
