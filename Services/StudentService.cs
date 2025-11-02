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
    public async Task<bool> DeleteStudentAsync(Guid id, CancellationToken ct = default)
    {
        var student = await _unitOfWork.Students.GetByIdAsync(id, ct);
        if (student is null)
        {
            return false;
        }

        _unitOfWork.Students.Delete(student);
        await _unitOfWork.SaveChangesAsync(ct);

        return true;
    }
}
