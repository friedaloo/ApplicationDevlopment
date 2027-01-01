using coursework.Data;
using coursework.Models;

namespace coursework.Services;

public static class StudentService
{
    public static List<Student> GetStudents(string searchText, int? semester, string? programme = null)
    {
        var search = searchText.Trim();

        return StudentData.Students
            .Where(student => MatchesSearch(student, search))
            .Where(student => semester == null || student.Semester == semester)
            .Where(student => string.IsNullOrEmpty(programme) || student.Programme == programme)
            .ToList();
    }

    public static bool StudentIdExists(string studentId)
    {
        return StudentData.Students.Any(student => HasId(student, studentId));
    }

    public static void AddStudent(Student student)
    {
        StudentData.Students.Add(student);
    }

    public static void UpdateStudent(Student updatedStudent)
    {
        var index = StudentData.Students.FindIndex(student => HasId(student, updatedStudent.StudentId));

        if (index >= 0)
        {
            StudentData.Students[index] = updatedStudent;
        }
    }

    public static void DeleteStudent(string studentId)
    {
        StudentData.Students.RemoveAll(student => HasId(student, studentId));
    }

    private static bool MatchesSearch(Student student, string search)
    {
        return student.Name.Contains(search, StringComparison.OrdinalIgnoreCase)
            || student.StudentId.Contains(search, StringComparison.OrdinalIgnoreCase)
            || student.Programme.Contains(search, StringComparison.OrdinalIgnoreCase);
    }

    private static bool HasId(Student student, string studentId)
    {
        return student.StudentId.Equals(studentId.Trim(), StringComparison.OrdinalIgnoreCase);
    }
}
