using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Services.Interfaces;
using View.Mappers;
using View.ViewModels;

namespace View.Controllers;

public class StudentsController : Controller
{
    private readonly IStudentService _studentService;
    private readonly IGroupService _groupService;

    public StudentsController(IStudentService studentService, IGroupService groupService)
    {
        _studentService = studentService ?? throw new ArgumentNullException(nameof(studentService));
        _groupService = groupService ?? throw new ArgumentNullException(nameof(groupService));
    }

    public async Task<IActionResult> Index(Guid? groupId, CancellationToken ct)
    {
        var students = !groupId.HasValue
            ? await _studentService.GetAllStudentsAsync(ct)
            : await _studentService.GetStudentsByGroupAsync(groupId.Value, ct);

        var viewModels = students.ToViewModels().ToList();

        ViewBag.SelectedGroupId = groupId;
        return View(viewModels);
    }

    [HttpGet]
    public async Task<IActionResult> Create(Guid? groupId, CancellationToken ct)
    {
        var groups = await _groupService.GetAllGroupsAsync(ct);

        var model = new StudentViewModel
        {
            GroupId = groupId ?? Guid.Empty,
            AvailableGroups = groups.Select(g => new SelectListItem
            {
                Value = g.GroupId.ToString(),
                Text = $"{g.Name} ({g.Course?.Name})"
            }).ToList()
        };

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Create(StudentViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            await _studentService.CreateStudentAsync(model.FirstName, model.LastName, model.GroupId, ct);
            TempData["SuccessMessage"] = "Student created successfully";
            return RedirectToAction(nameof(Index), new { groupId = model.GroupId });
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
        var student = await _studentService.GetStudentByIdAsync(id, ct);
        if (student == null)
        {
            return NotFound();
        }

        var model = student.ToViewModel();

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Guid id, StudentViewModel model, CancellationToken ct)
    {
        if (id != model.Id)
        {
            return BadRequest(ModelState);
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var success = await _studentService.UpdateStudentAsync(id, model.FirstName, model.LastName, ct);

        if (!success)
        {
            TempData["ErrorMessage"] = "Failed to update student";
            return View(model);
        }

        TempData["SuccessMessage"] = "Student updated successfully";
        return RedirectToAction(nameof(Index), new { groupId = model.GroupId });
    }

    [HttpPost]
    public async Task<IActionResult> Delete(Guid id, Guid? groupId, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var deleteResult = await _studentService.DeleteStudentAsync(id, ct);

        if (!deleteResult.IsSuccess)
        {
            TempData["ErrorMessage"] = deleteResult.ErrorMessage;
        }
        else
        {
            TempData["SuccessMessage"] = "Student deleted successfully";
        }

        return RedirectToAction(nameof(Index), new { groupId });
    }
}
