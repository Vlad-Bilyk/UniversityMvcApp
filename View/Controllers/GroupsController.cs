using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Services.Interfaces;
using View.Mappers;
using View.ViewModels;

namespace View.Controllers;

public class GroupsController : Controller
{
    private readonly IGroupService _groupService;
    private readonly ICourseService _courseService;

    public GroupsController(IGroupService groupService, ICourseService courseService)
    {
        _groupService = groupService ?? throw new ArgumentNullException(nameof(groupService));
        _courseService = courseService ?? throw new ArgumentNullException(nameof(courseService));
    }

    public async Task<IActionResult> Index(Guid? courseId, CancellationToken ct)
    {
        var groups = !courseId.HasValue
            ? await _groupService.GetAllGroupsAsync(ct)
            : await _groupService.GetGroupsByCourseAsync(courseId.Value, ct);

        var viewModels = groups.ToViewModels().ToList();

        ViewBag.SelectedCourseId = courseId;
        return View(viewModels);
    }

    [HttpGet]
    public async Task<IActionResult> Create(Guid? courseId, CancellationToken ct)
    {
        var courses = await _courseService.GetAllCoursesAsync(ct);

        var model = new GroupViewModel
        {
            CourseId = courseId ?? Guid.Empty,
            AvailableCourses = courses.Select(c => new SelectListItem
            {
                Value = c.CourseId.ToString(),
                Text = c.Name,
            }).ToList()
        };

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Create(GroupViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            await _groupService.CreateGroupAsync(model.Name, model.CourseId, ct);
            TempData["SuccessMessage"] = "Group created successfully";
            return RedirectToAction(nameof(Index), new { courseId = model.CourseId });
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
        var group = await _groupService.GetGroupByIdAsync(id, ct);
        if (group is null)
        {
            return NotFound();
        }

        var model = group.ToViewModel();
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Guid id, GroupViewModel model, CancellationToken ct)
    {
        if (id != model.Id)
        {
            return BadRequest(ModelState);
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var success = await _groupService.UpdateGroupAsync(id, model.Name, ct);

        if (!success)
        {
            TempData["ErrorMessage"] = "Failed to update group";
            return View(model);
        }

        TempData["SuccesssMessage"] = "Group updated successfully";
        return RedirectToAction(nameof(Index), new { courseId = model.CourseId });
    }

    [HttpPost]
    public async Task<IActionResult> Delete(Guid id, Guid? courseId, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var deleteResult = await _groupService.DeleteGroupAsync(id, ct);

        if (!deleteResult.IsSuccess)
        {
            TempData["ErrorMessage"] = deleteResult.ErrorMessage;
        }
        else
        {
            TempData["SuccessMessage"] = "Group deleted successfully";
        }

        return RedirectToAction(nameof(Index), new { courseId });
    }
}
