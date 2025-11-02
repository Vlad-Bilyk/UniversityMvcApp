using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using View.ViewModels;

namespace View.Controllers;

public class GroupsController : Controller
{
    private readonly IGroupService _groupService;

    public GroupsController(IGroupService groupService)
    {
        _groupService = groupService ?? throw new ArgumentNullException(nameof(groupService));
    }

    public async Task<IActionResult> Index(Guid? courseId, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var groups = courseId.HasValue
            ? await _groupService.GetGroupsByCourseAsync(courseId.Value, ct)
            : await _groupService.GetAllGroupsAsync(ct);

        var viewModels = groups.Select(g => new GroupViewModel
        {
            Id = g.GroupId,
            Name = g.Name,
            CourseId = g.CourseId,
            CourseName = g.Course?.Name ?? string.Empty,
            StudentCount = g.Students?.Count ?? 0
        }).ToList();

        ViewBag.SelectedCourseId = courseId;
        return View(viewModels);
    }
}
