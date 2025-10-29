namespace Model.Entities;

public class Course
{
    public const int NameMaxLength = 200;
    public const int DescriptionMaxLength = 1000;

    public Guid CourseId { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }

    public ICollection<Group> Groups { get; set; } = [];

}
