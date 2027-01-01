using coursework.Models;

namespace coursework.Data;

// Temporary storage. The list is empty again every time the app restarts.
public static class TeacherData
{
    public static List<Teacher> Teachers { get; } = [];
}
