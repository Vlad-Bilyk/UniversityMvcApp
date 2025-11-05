using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace View.ViewModels;

public class StudentViewModel
{
    public Guid Id { get; set; }

    [Required(ErrorMessage = "First name is required")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "First name must be between 2 and 100 characters")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Last name is required")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Last name must be between 2 and 100 characters")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Group is required")]
    public Guid GroupId { get; set; }

    public string GroupName { get; set; } = string.Empty;
    public string CourseName { get; set; } = string.Empty;

    // For dropdown in Create/Edit
    public List<SelectListItem>? AvailableGroups { get; set; }
}
