using Microsoft.EntityFrameworkCore;
using Model.Entities;

namespace Infrastructure.Data;

public class AppDbContext : DbContext
{
    public DbSet<Course> Courses { get; set; }
    public DbSet<Group> Groups { get; set; }
    public DbSet<Student> Students { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Group>(g =>
        {
            g.Property(x => x.Name).IsRequired().HasMaxLength(Group.NameMaxLength);

            g.HasMany(x => x.Students)
            .WithOne(s => s.Group)
            .HasForeignKey(x => x.GroupId)
            .OnDelete(DeleteBehavior.Restrict);

            g.HasOne(x => x.Course)
            .WithMany(c => c.Groups)
            .HasForeignKey(x => x.CourseId)
            .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Student>(s =>
        {
            s.Property(x => x.FirstName).IsRequired().HasMaxLength(Student.FirstNameMaxLength);
            s.Property(x => x.LastName).IsRequired().HasMaxLength(Student.LastNameMaxLength);
        });

        modelBuilder.Entity<Course>(c =>
        {
            c.Property(x => x.Name).IsRequired().HasMaxLength(Course.NameMaxLength);
            c.Property(x => x.Description).IsRequired().HasMaxLength(Course.DescriptionMaxLength);
        });

    }
}
