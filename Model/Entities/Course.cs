namespace Model.Entities;

public class Course
{
    public const int NameMaxLength = 200;
    public const int DescriptionMaxLength = 1000;

    public Guid CourseId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public ICollection<Group> Groups { get; set; } = [];
}
