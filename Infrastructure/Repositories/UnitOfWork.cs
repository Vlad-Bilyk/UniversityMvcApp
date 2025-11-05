using Infrastructure.Data;
using Services.Interfaces.Repository;

namespace Infrastructure.Repositories;

/// <summary>
/// Implementation of Unit of Work
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _db;
    public ICourseRepository Courses { get; }
    public IGroupRepository Groups { get; }
    public IStudentRepository Students { get; }

    public UnitOfWork(AppDbContext db, ICourseRepository courseRepository, IGroupRepository groupRepository,
        IStudentRepository studentRepository)
    {
        _db = db ?? throw new ArgumentNullException(nameof(db));
        Courses = courseRepository ?? throw new ArgumentNullException(nameof(courseRepository));
        Groups = groupRepository ?? throw new ArgumentNullException(nameof(groupRepository));
        Students = studentRepository ?? throw new ArgumentNullException(nameof(studentRepository));
    }

    /// <inheritdoc/>
    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        return await _db.SaveChangesAsync(ct);
    }
}
