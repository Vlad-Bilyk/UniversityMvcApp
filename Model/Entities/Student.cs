namespace Model.Entities;

public class Student
{
    public const int FirstNameMaxLength = 100;
    public const int LastNameMaxLength = 100;

    public Guid StudentId { get; set; }
    public Guid GroupId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;

    public Group Group { get; set; } = null!;

}
