using System.Collections.Generic;
using coursework.Models;

namespace coursework.Data;

public static class StudentData
{
    public static List<Student> Students { get; } = new List<Student>()
    {
        new Student
        {
            StudentId = "ST001",
            Name = "Yathechya Shrestha",
            Programme = "Computing",
            Semester = 5
        },

        new Student
        {
            StudentId = "ST002",
            Name = "Salty Water chan",
            Programme = "Computing",
            Semester = 5
        },

        new Student
        {
            StudentId = "ST003",
            Name = "Uniwawa shrestha",
            Programme = "Computing",
            Semester = 5
        },

        new Student
        {
            StudentId = "ST004",
            Name = "OH DOST",
            Programme = "Computing",
            Semester = 5
        },

        new Student
        {
            StudentId = "ST005",
            Name = "Professor Gaurab",
            Programme = "Computing",
            Semester = 5
        },

        new Student
        {
            StudentId = "ST006",
            Name = "Gravity generator dilip",
            Programme = "Computing",
            Semester = 5
        },

        new Student
        {
            StudentId = "ST007",
            Name = "Aayush Shrestha",
            Programme = "Networking",
            Semester = 1
        }
    };
}
