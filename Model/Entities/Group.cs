namespace Model.Entities;

public class Group
{
    public const int NameMaxLength = 200;

    public Guid GroupId { get; set; }
    public Guid CourseId { get; set; }
    public required string Name { get; set; }

    public Course Course { get; set; } = null!;
    public ICollection<Student> Students { get; set; } = [];

}
