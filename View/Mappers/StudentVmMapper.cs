using Model.Entities;
using View.ViewModels;

namespace View.Mappers;

public static class StudentVmMapper
{
    public static StudentViewModel ToViewModel(this Student student)
    {
        return new StudentViewModel
        {
            Id = student.StudentId,
            FirstName = student.FirstName,
            LastName = student.LastName,
            GroupId = student.GroupId,
            GroupName = student.Group?.Name ?? string.Empty,
            CourseName = student.Group?.Course.Name ?? string.Empty
        };
    }

    public static IEnumerable<StudentViewModel> ToViewModels(this IEnumerable<Student> students)
    {
        return students.Select(s => s.ToViewModel());
    }
}
