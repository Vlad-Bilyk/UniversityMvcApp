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

    public StudentService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    /// <inheritdoc/>
    public async Task<Student?> GetStudentByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _unitOfWork.Students.GetByIdAsync(id, ct);
    }

    public async Task<IReadOnlyList<Student>> GetAllStudentsAsync(CancellationToken ct = default)
    {
        return await _unitOfWork.Students.GetAllStudentsWithDetailsAsync(ct);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<Student>> GetStudentsByGroupAsync(Guid groupId, CancellationToken ct = default)
    {
        return await _unitOfWork.Students.GetStudentsByGroupAsync(groupId, ct);
    }

    /// <inheritdoc/>
    public async Task<Student> CreateStudentAsync(string firstName, string lastName, Guid groupId, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(firstName))
        {
            throw new ArgumentException("First name is required", nameof(firstName));
        }

        if (string.IsNullOrWhiteSpace(lastName))
        {
            throw new ArgumentException("Last name is required", nameof(lastName));
        }

        _ = await _unitOfWork.Groups.GetByIdAsync(groupId, ct)
            ?? throw new ArgumentException("Group not found", nameof(groupId));

        var student = new Student
        {
            StudentId = Guid.NewGuid(),
            FirstName = firstName.Trim(),
            LastName = lastName.Trim(),
            GroupId = groupId
        };

        await _unitOfWork.Students.AddAsync(student, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return student;
    }

    /// <inheritdoc/>
    public async Task<bool> UpdateStudentAsync(Guid id, string firstName, string lastName, CancellationToken ct = default)
    {
        if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName))
        {
            return false;
        }

        var student = await _unitOfWork.Students.GetByIdAsync(id, ct);
        if (student is null)
        {
            return false;
        }

        student.FirstName = firstName.Trim();
        student.LastName = lastName.Trim();
        _unitOfWork.Students.Update(student);
        await _unitOfWork.SaveChangesAsync(ct);

        return true;
    }

    /// <inheritdoc/>
    public async Task<DeleteResult> DeleteStudentAsync(Guid id, CancellationToken ct = default)
    {
        var student = await _unitOfWork.Students.GetByIdAsync(id, ct);
        if (student is null)
        {
            return new(false, "Student not found");
        }

        _unitOfWork.Students.Delete(student);
        await _unitOfWork.SaveChangesAsync(ct);

        return new(true, null);
    }
}
