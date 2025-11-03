using Microsoft.Extensions.Logging;
using Model.DTOs;
using Model.Entities;
using Services.Interfaces;
using Services.Interfaces.Repository;

namespace Services;

/// <summary>
/// Implementation of student service
/// </summary>
public class StudentService : IStudentService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<StudentService> _logger;

    public StudentService(IUnitOfWork unitOfWork, ILogger<StudentService> logger)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc/>
    public async Task<Student?> GetStudentByIdAsync(Guid id, CancellationToken ct = default)
    {
        var student = await _unitOfWork.Students.GetByIdAsync(id, ct);
        if (student is null)
        {
            _logger.LogWarning("GetStudentByIdAsync: Student with ID {StudentId} not found", id);
            return null;
        }

        return student;
    }

    public async Task<IReadOnlyList<Student>> GetAllStudentsAsync(CancellationToken ct = default)
    {
        return await _unitOfWork.Students.GetAllStudentsWithDetailsAsync(ct);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<Student>> GetStudentsByGroupAsync(Guid groupId, CancellationToken ct = default)
    {
        var group = await _unitOfWork.Groups.GetByIdAsync(groupId, ct);
        if (group is null)
        {
            _logger.LogWarning("GetStudentsByGroupAsync: Group with ID {GroupId} not found", groupId);
            throw new ArgumentException("Group not found", nameof(groupId));
        }

        return await _unitOfWork.Students.GetStudentsByGroupAsync(groupId, ct);
    }

    /// <inheritdoc/>
    public async Task<Student> CreateStudentAsync(string firstName, string lastName, Guid groupId, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(firstName))
        {
            _logger.LogWarning("CreateStudentAsync: Missing first name");
            throw new ArgumentException("First name is required", nameof(firstName));
        }

        if (string.IsNullOrWhiteSpace(lastName))
        {
            _logger.LogWarning("CreateStudentAsync: Missing last name");
            throw new ArgumentException("Last name is required", nameof(lastName));
        }

        var group = await _unitOfWork.Groups.GetByIdAsync(groupId, ct);

        if (group is null)
        {
            _logger.LogWarning("CreateStudentAsync: Group with ID {GroupId} not found", groupId);
            throw new ArgumentException("Group not found", nameof(groupId));
        }

        var student = new Student
        {
            StudentId = Guid.NewGuid(),
            FirstName = firstName.Trim(),
            LastName = lastName.Trim(),
            GroupId = groupId
        };

        try
        {
            await _unitOfWork.Students.AddAsync(student, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            _logger.LogInformation("CreateStudentAsync: Student {StudentId} ({FullName}) successfully created in group {GroupId}",
                student.StudentId, $"{student.FirstName} {student.LastName}", groupId);
            return student;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "CreateStudentAsync: Failed to persist student {FullName} in group {GroupId}",
                $"{student.FirstName} {student.LastName}", groupId);
            throw;
        }
    }

    /// <inheritdoc/>
    public async Task<bool> UpdateStudentAsync(Guid id, string firstName, string lastName, CancellationToken ct = default)
    {
        if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName))
        {
            _logger.LogWarning("UpdateStudentAsync: Validation failed for student {StudentId}", id);
            return false;
        }

        var student = await _unitOfWork.Students.GetByIdAsync(id, ct);
        if (student is null)
        {
            _logger.LogWarning("UpdateStudentAsync: Student with ID {StudentId} not found", id);
            return false;
        }

        student.FirstName = firstName.Trim();
        student.LastName = lastName.Trim();

        try
        {
            _unitOfWork.Students.Update(student);
            await _unitOfWork.SaveChangesAsync(ct);

            _logger.LogInformation("UpdateStudentAsync: Student {StudentId} successfully updated", id);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "UpdateStudentAsync: Failed to update student {StudentId}", id);
            throw;
        }
    }

    /// <inheritdoc/>
    public async Task<DeleteResult> DeleteStudentAsync(Guid id, CancellationToken ct = default)
    {
        var student = await _unitOfWork.Students.GetByIdAsync(id, ct);
        if (student is null)
        {
            _logger.LogWarning("DeleteStudentAsync: Student with ID {StudentId} not found", id);
            return new(false, "Student not found");
        }

        try
        {
            _unitOfWork.Students.Delete(student);
            await _unitOfWork.SaveChangesAsync(ct);

            _logger.LogInformation("DeleteStudentAsync: Student {StudentId} successfully deleted", id);
            return new(true, null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "DeleteStudentAsync: Failed to delete student {StudentId}", id);
            throw;
        }
    }
}
