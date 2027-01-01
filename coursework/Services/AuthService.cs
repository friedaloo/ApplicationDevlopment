using coursework.Data;
using coursework.Models;

namespace coursework.Services;

public static class AuthService
{
    public static Teacher? CurrentTeacher { get; private set; }

    public static bool IsLoggedIn => CurrentTeacher != null;

    public static bool HasAccount => TeacherData.Teachers.Count > 0;

    public static void SignUp(string name, string password)
    {
        var teacher = new Teacher
        {
            Name = name.Trim(),
            PasswordHash = PasswordService.Hash(password)
        };

        TeacherData.Teachers.Add(teacher);
        CurrentTeacher = teacher;
    }

    public static bool LogIn(string name, string password)
    {
        var teacher = TeacherData.Teachers.Find(teacher =>
            teacher.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase));

        if (teacher == null || !PasswordService.IsCorrect(password, teacher.PasswordHash))
        {
            return false;
        }

        CurrentTeacher = teacher;
        return true;
    }

    public static void LogOut()
    {
        CurrentTeacher = null;
    }
}
