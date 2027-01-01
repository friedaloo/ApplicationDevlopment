using System.ComponentModel.DataAnnotations;

namespace coursework.Models;

public class Student
{
    [Required(ErrorMessage = "Enter a student ID.")]
    public string StudentId { get; set; } = "";

    [Required(ErrorMessage = "Enter the student's name.")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Choose a programme.")]
    public string Programme { get; set; } = "";

    [Range(1, 6, ErrorMessage = "Choose a semester.")]
    public int Semester { get; set; }

    public bool IsActive { get; set; } = true;

    // The picture is stored as text, so an <img> tag can show it directly.
    public string? Photo { get; set; }

    // The edit form works on a copy, so pressing Cancel leaves the original unchanged.
    public Student Copy() => (Student)MemberwiseClone();
}
