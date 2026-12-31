using System;
using System.Collections.Generic;
using System.Linq;
using coursework.Data;
using coursework.Models;

namespace coursework.Services;

public static class StudentService
{
    public static List<Student> GetStudents(
        string searchText,
        int? semester)
    {
        List<Student> students = StudentData.Students;

        if (!string.IsNullOrWhiteSpace(searchText))
        {
            searchText = searchText.Trim();

            students = students
                .Where(student =>
                    student.Name.Contains(
                        searchText,
                        StringComparison.OrdinalIgnoreCase)
                    ||
                    student.StudentId.Contains(
                        searchText,
                        StringComparison.OrdinalIgnoreCase)
                    ||
                    student.Programme.Contains(
                        searchText,
                        StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        if (semester != null)
        {
            students = students
                .Where(student => student.Semester == semester)
                .ToList();
        }

        return students;
    }
}
