namespace Services.Interfaces.Repository;

/// <summary>
/// Defines a unit of work that coordinates the work of multiple repositories.
/// </summary>
public interface IUnitOfWork
{
    ICourseRepository Courses { get; }
    IGroupRepository Groups { get; }
    IStudentRepository Students { get; }

    /// <summary>
    /// Save all tracked changes as a single unit.
    /// </summary>
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
