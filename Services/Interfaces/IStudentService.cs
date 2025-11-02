using Model.DTOs;
using Model.Entities;

namespace Services.Interfaces;

/// <summary>
/// Service for student operations
/// </summary>
public interface IStudentService
{
    /// <summary>
    /// Gets student by identifier
    /// </summary>
    Task<Student?> GetStudentByIdAsync(Guid id, CancellationToken ct = default);

    /// <summary>
    /// Gets all students
    /// </summary>
    Task<IReadOnlyList<Student>> GetAllStudentsAsync(CancellationToken ct = default);

    /// <summary>
    /// Gets all students in a specific group
    /// </summary>
    Task<IReadOnlyList<Student>> GetStudentsByGroupAsync(Guid groupId, CancellationToken ct = default);

    /// <summary>
    /// Creates student
    /// </summary>
    Task<Student> CreateStudentAsync(string firstName, string lastName, Guid groupId, CancellationToken ct = default);

    /// <summary>
    /// Updates student information
    /// </summary>
    Task<bool> UpdateStudentAsync(Guid id, string firstName, string lastName, CancellationToken ct = default);

    /// <summary>
    /// Deletes a student
    /// </summary>
    /// <returns>A <see cref="DeleteResult"/> indicating success or error details</returns>
    Task<DeleteResult> DeleteStudentAsync(Guid id, CancellationToken ct = default);
}
