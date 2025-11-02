using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace View.ViewModels;

public class GroupViewModel
{
    public Guid Id { get; set; }

    [Required(ErrorMessage = "Group name is required")]
    [StringLength(200, MinimumLength = 2, ErrorMessage = "Group name must be between 2 and 200 characters")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Course is required")]
    public Guid CourseId { get; set; }

    public string CourseName { get; set; } = string.Empty;
    public int StudentCount { get; set; }

    // For dropdown in Create/Edit
    public List<SelectListItem>? AvailableCourses { get; set; }
}
