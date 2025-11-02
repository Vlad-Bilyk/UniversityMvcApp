using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using View.ViewModels;

namespace View.Controllers;

public class StudentsController : Controller
{
    private readonly IStudentService _studentService;

    public StudentsController(IStudentService studentService)
    {
        _studentService = studentService ?? throw new ArgumentNullException(nameof(studentService));
    }

    public async Task<IActionResult> Index(Guid? groupId, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var students = groupId.HasValue
            ? await _studentService.GetStudentsByGroupAsync(groupId.Value, ct)
            : await _studentService.GetAllStudentsAsync(ct);

        var viewModels = students.Select(s => new StudentViewModel
        {
            Id = s.StudentId,
            FirstName = s.FirstName,
            LastName = s.LastName,
            GroupId = s.GroupId,
            GroupName = s.Group?.Name ?? string.Empty,
            CourseName = s.Group?.Course.Name ?? string.Empty
        }).ToList();

        ViewBag.SelectedGroupId = groupId;
        return View(viewModels);
    }
}
