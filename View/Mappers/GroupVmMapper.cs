using Model.Entities;
using View.ViewModels;

namespace View.Mappers;

public static class GroupVmMapper
{
    public static GroupViewModel ToViewModel(this Group group)
    {
        return new GroupViewModel
        {
            Id = group.GroupId,
            Name = group.Name,
            CourseId = group.CourseId,
            CourseName = group.Course?.Name ?? string.Empty,
            StudentCount = group.Students?.Count ?? 0
        };
    }

    public static IEnumerable<GroupViewModel> ToViewModels(this IEnumerable<Group> groups)
    {
        return groups.Select(g => g.ToViewModel());
    }
}
