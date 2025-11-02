using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using View.ViewModels;

namespace View.Controllers;

public class CoursesController : Controller
{
    private readonly ICourseService _courseService;

    public CoursesController(ICourseService courseService)
    {
        _courseService = courseService ?? throw new ArgumentNullException(nameof(courseService));
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var courses = await _courseService.GetAllCoursesAsync(ct);

        var viewModels = courses.Select(c => new CourseViewModel
        {
            Id = c.CourseId,
            Name = c.Name,
            Description = c.Description,
            GroupCount = c.Groups?.Count ?? 0
        }).ToList();

        return View(viewModels);
    }
}
