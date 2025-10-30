using Infrastructure.Data;
using Model.Entities;
using Services.Interfaces.Repository;

namespace Infrastructure.Repositories;

/// <summary>
/// Provides operations for managing students.
/// </summary>
public class StudentRepository : Repository<Student>, IStudentRepository
{
    public StudentRepository(AppDbContext db) : base(db)
    {
    }
}
