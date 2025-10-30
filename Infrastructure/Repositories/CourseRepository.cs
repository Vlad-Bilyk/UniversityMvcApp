using Infrastructure.Data;
using Model.Entities;
using Services.Interfaces.Repository;

namespace Infrastructure.Repositories;

/// <summary>
/// Provides operations for managing courses.
/// </summary>
public class CourseRepository : Repository<Course>, ICourseRepository
{
    public CourseRepository(AppDbContext db) : base(db)
    {
    }
}
