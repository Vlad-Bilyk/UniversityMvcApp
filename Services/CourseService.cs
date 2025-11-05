using Microsoft.Extensions.Logging;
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
    private readonly ILogger<CourseService> _logger;

    public CourseService(IUnitOfWork unitOfWork, ILogger<CourseService> logger)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<Course>> GetAllCoursesAsync(CancellationToken ct = default)
    {
        return await _unitOfWork.Courses.GetAllCoursesWithGroupsAsync(ct);
    }

    /// <inheritdoc/>
    public async Task<Course?> GetCourseByIdAsync(Guid id, CancellationToken ct = default)
    {
        var course = await _unitOfWork.Courses.GetByIdAsync(id, ct);
        if (course is null)
        {
            _logger.LogWarning("GetCourseByIdAsync: Course with ID {CourseId} not found", id);
            return null;
        }

        return course;
    }

    /// <inheritdoc/>
    public async Task<Course> CreateCourseAsync(CourseUpsertDto upsertDto, CancellationToken ct = default)
    {
        if (string.IsNullOrEmpty(upsertDto.Name))
        {
            _logger.LogWarning("CreateCourseAsync: Missing course name");
            throw new ArgumentException("Course name is required");
        }

        if (string.IsNullOrEmpty(upsertDto.Description))
        {
            _logger.LogWarning("CreateCourseAsync: Missing course description");
            throw new ArgumentException("Course description is required");
        }

        var course = new Course
        {
            CourseId = Guid.NewGuid(),
            Name = upsertDto.Name.Trim(),
            Description = upsertDto.Description.Trim(),
        };

        try
        {
            await _unitOfWork.Courses.AddAsync(course, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            _logger.LogInformation("CreateCourseAsync: Course {CourseId} ({Name}) successfully created", course.CourseId, course.Name);
            return course;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "CreateCourseAsync: Failed to persist course {CourseId} ({Name})", course.CourseId, course.Name);
            throw;
        }
    }

    /// <inheritdoc/>
    public async Task<bool> UpdateCourseAsync(Guid id, CourseUpsertDto upsertDto, CancellationToken ct = default)
    {
        if (string.IsNullOrEmpty(upsertDto.Name) || string.IsNullOrEmpty(upsertDto.Description))
        {
            _logger.LogWarning("UpdateCourseAsync: Validation failed for course {CourseId}", id);
            return false;
        }

        var course = await _unitOfWork.Courses.GetByIdAsync(id, ct);
        if (course is null)
        {
            _logger.LogWarning("UpdateCourseAsync: Course with ID {CourseId} not found", id);
            return false;
        }

        course.Name = upsertDto.Name.Trim();
        course.Description = upsertDto.Description.Trim();

        try
        {
            _unitOfWork.Courses.Update(course);
            await _unitOfWork.SaveChangesAsync(ct);

            _logger.LogInformation("UpdateCourseAsync: Course {CourseId} successfully updated", id);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "UpdateCourseAsync: Failed to update course {CourseId}", id);
            throw;
        }
    }

    /// <inheritdoc/>
    public async Task<DeleteResult> DeleteCourseAsync(Guid id, CancellationToken ct = default)
    {
        var course = await _unitOfWork.Courses.GetCourseWithGroupsAsync(id, ct);

        if (course is null)
        {
            _logger.LogWarning("DeleteCourseAsync: Course with ID {CourseId} not found", id);
            return new(false, "Course not found");
        }

        if (course.Groups.Count > 0)
        {
            _logger.LogWarning("DeleteCourseAsync: Cannot delete course {CourseId} because it has {GroupCount} groups", id, course.Groups.Count);
            return new(false, "Cannot delete course with groups. Please remove all related groups first.");
        }

        try
        {
            _unitOfWork.Courses.Delete(course);
            await _unitOfWork.SaveChangesAsync(ct);

            _logger.LogInformation("DeleteCourseAsync: Course {CourseId} successfully deleted", id);
            return new(true, null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "DeleteCourseAsync: Failed to delete course {CourseId}", id);
            throw;
        }
    }
}
