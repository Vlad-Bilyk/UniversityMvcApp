namespace Model.Entities;

public class Student
{
    public const int FirstNameMaxLength = 100;
    public const int LastNameMaxLength = 100;

    public Guid StudentId { get; set; }
    public Guid GroupId { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }

    public Group Group { get; set; } = null!;

}
