using Model.Entities;
using View.ViewModels;

namespace View.Mappers;

public static class CourseVmMapper
{
    public static CourseViewModel ToViewModel(this Course course)
    {
        return new CourseViewModel
        {
            Id = course.CourseId,
            Name = course.Name,
            Description = course.Description,
            GroupCount = course.Groups?.Count ?? 0
        };
    }

    public static IEnumerable<CourseViewModel> ToViewModels(this IEnumerable<Course> courses)
    {
        return courses.Select(c => c.ToViewModel());
    }
}
