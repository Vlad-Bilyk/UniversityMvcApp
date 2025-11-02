using Microsoft.AspNetCore.Mvc;
using Model.DTOs;
using Services.Interfaces;
using View.Mappers;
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
        var viewModels = courses.ToViewModels().ToList();

        return View(viewModels);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new CourseViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Create(CourseViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var upsertDto = new CourseUpsertDto
        {
            Name = model.Name,
            Description = model.Description
        };

        try
        {
            await _courseService.CreateCourseAsync(upsertDto, ct);
            TempData["SuccessMessage"] = "Course created successfully";
            return RedirectToAction(nameof(Index));
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id, CancellationToken ct)
    {
        var course = await _courseService.GetCourseByIdAsync(id, ct);
        if (course is null)
        {
            return NotFound();
        }

        var model = course.ToViewModel();

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Guid id, CourseViewModel model, CancellationToken ct)
    {
        if (id != model.Id)
        {
            return BadRequest(ModelState);
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var upsertDto = new CourseUpsertDto
        {
            Name = model.Name,
            Description = model.Description,
        };

        var success = await _courseService.UpdateCourseAsync(id, upsertDto, ct);

        if (!success)
        {
            TempData["ErrorMessage"] = "Failed to update course";
            return View(model);
        }

        TempData["SuccessMessage"] = "Course update succssfully";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var deleteResult = await _courseService.DeleteCourseAsync(id, ct);

        if (!deleteResult.IsSuccess)
        {
            TempData["ErrorMessage"] = deleteResult.ErrorMessage;
        }
        else
        {
            TempData["SuccessMessage"] = "Course deleted successfully";
        }

        return RedirectToAction(nameof(Index));
    }
}
