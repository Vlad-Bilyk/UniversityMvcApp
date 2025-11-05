using System.ComponentModel.DataAnnotations;

namespace View.ViewModels;

public class CourseViewModel
{
    public Guid Id { get; set; }

    [Required(ErrorMessage = "Course name is required")]
    [StringLength(200, MinimumLength = 2, ErrorMessage = "Course name must be between 2 and 200 characters")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description field is required")]
    [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
    public string Description { get; set; } = string.Empty;

    public int GroupCount { get; set; }
}
