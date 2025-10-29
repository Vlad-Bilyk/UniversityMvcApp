using Microsoft.EntityFrameworkCore;
using Model.Entities;
using Services.Interfaces;

namespace Infrastructure.Data.Seed;

/// <summary>
/// Seeding a database with initial data
/// </summary>
public class DbSeeder : IDbSeeder
{
    private readonly AppDbContext _db;

    public DbSeeder(AppDbContext db)
    {
        _db = db ?? throw new ArgumentNullException(nameof(db));
    }

    /// <inheritdoc/>
    public async Task SeedAsync()
    {
        await using var tx = await _db.Database.BeginTransactionAsync();

        if (!await _db.Courses.AnyAsync())
        {
            await AddCoursesAsync();
        }

        if (!await _db.Groups.AnyAsync())
        {
            await AddGroupsAsync();
        }

        if (!await _db.Students.AnyAsync())
        {
            await AddStudentsAsync();
        }

        await tx.CommitAsync();
    }

    private async Task AddCoursesAsync()
    {
        var courses = new List<Course>
        {
            new() { CourseId = Guid.NewGuid(), Name = "Mathematics", Description = "An introduction to mathematical concepts." },
            new() { CourseId = Guid.NewGuid(), Name = "Physics", Description = "Fundamentals of physics and its applications." },
            new() { CourseId = Guid.NewGuid(), Name = "Chemistry", Description = "Basics of chemical reactions and compounds." }
        };

        _db.Courses.AddRange(courses);
        await _db.SaveChangesAsync();

    }

    private async Task AddGroupsAsync()
    {
        var mathCourse = await _db.Courses.FirstAsync(c => c.Name == "Mathematics");
        var physicsCourse = await _db.Courses.FirstAsync(c => c.Name == "Physics");
        var chemistryCourse = await _db.Courses.FirstAsync(c => c.Name == "Chemistry");

        var groups = new List<Group>
        {
            new() { GroupId = Guid.NewGuid(), Name = "MATH-101", CourseId = mathCourse.CourseId },
            new() { GroupId = Guid.NewGuid(), Name = "MATH-102", CourseId = mathCourse.CourseId },
            new() { GroupId = Guid.NewGuid(), Name = "MATH-103", CourseId = mathCourse.CourseId },
            new() { GroupId = Guid.NewGuid(), Name = "PHYS-101", CourseId = physicsCourse.CourseId },
            new() { GroupId = Guid.NewGuid(), Name = "CHEM-101", CourseId = chemistryCourse.CourseId },
            new() { GroupId = Guid.NewGuid(), Name = "CHEM-102", CourseId = chemistryCourse.CourseId }
        };

        _db.Groups.AddRange(groups);
        await _db.SaveChangesAsync();
    }

    private async Task AddStudentsAsync()
    {
        var mathGroup101 = await _db.Groups.FirstAsync(g => g.Name == "MATH-101");
        var mathGroup102 = await _db.Groups.FirstAsync(g => g.Name == "MATH-102");
        var physicsGroup101 = await _db.Groups.FirstAsync(g => g.Name == "PHYS-101");
        var chemistryGroup101 = await _db.Groups.FirstAsync(g => g.Name == "CHEM-101");

        var students = new List<Student>
        {
            // Mathematics
            new() { StudentId = Guid.NewGuid(), FirstName = "John", LastName = "Brown", GroupId = mathGroup101.GroupId },
            new() { StudentId = Guid.NewGuid(), FirstName = "Emily", LastName = "Clark", GroupId = mathGroup101.GroupId },
            new() { StudentId = Guid.NewGuid(), FirstName = "Andrew", LastName = "Lopez", GroupId = mathGroup102.GroupId },

            // Physics
            new() { StudentId = Guid.NewGuid(), FirstName = "David", LastName = "Wilson", GroupId = physicsGroup101.GroupId },
            new() { StudentId = Guid.NewGuid(), FirstName = "Sophia", LastName = "Martinez", GroupId = physicsGroup101.GroupId },
            new() { StudentId = Guid.NewGuid(), FirstName = "Liam", LastName = "Taylor", GroupId = physicsGroup101.GroupId },
            new() { StudentId = Guid.NewGuid(), FirstName = "Emma", LastName = "Walker", GroupId = physicsGroup101.GroupId },

            // Chemistry
            new() { StudentId = Guid.NewGuid(), FirstName = "Michael", LastName = "Anderson", GroupId = chemistryGroup101.GroupId },
            new() { StudentId = Guid.NewGuid(), FirstName = "Olivia", LastName = "Perez", GroupId = chemistryGroup101.GroupId },
            new() { StudentId = Guid.NewGuid(), FirstName = "Noah", LastName = "King", GroupId = chemistryGroup101.GroupId }
        };

        _db.Students.AddRange(students);
        await _db.SaveChangesAsync();

    }
}
