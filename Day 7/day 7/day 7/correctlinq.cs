
using System;
using System.Collections.Generic;
using System.Linq;

// ==========================================
// MODULE 1 - MODELS / DTOs
// ==========================================

public record Student(
    int Id,
    string Name,
    string Department,
    int Age,
    double GPA
);

public record CourseEnrollment(
    int StudentId,
    string CourseName
);

public record StudentGroupingData(
    string Department,
    int TotalStudents,
    decimal AverageGPA
);

public record StudentSummary(
    string FullName,
    bool IsHonors
);

public record StudentCourseData(
    string StudentName,
    string CourseName
);


// ==========================================
// MODULE 2 - STUDENT SERVICE
// ==========================================

public class StudentService
{
    // ==========================================
    // DATA SOURCE
    // ==========================================

    public List<Student> GetStudents()
    {
        return
        [
            new(1, "Aarav",  "CS",   20, 8.9),
            new(2, "Priya",  "CS",   21, 9.4),
            new(3, "Rohan",  "ECE",  22, 7.2),
            new(4, "Ananya", "MECH", 20, 8.1),
            new(5, "Vikram", "CS",   23, 6.5),
            new(6, "Neha",   "ECE",  21, 8.9),
            new(7, "Kabir",  "MECH", 22, 7.8)
        ];
    }

    public List<CourseEnrollment> GetCourseEnrollments()
    {
        return
        [
            new(1, "Data Structures"),
            new(1, "Operating Systems"),
            new(2, "AI & ML"),
            new(3, "Digital Circuits"),
            new(6, "Embedded Systems")
        ];
    }


    // ==========================================
    // QUERY 1 - FILTERING (Where)
    // Goal: Find all Computer Science students.
    // ==========================================

    public List<Student> FilterStudents()
    {
        var students = GetStudents();

        return students
            .Where(s => s.Department == "CS")
            .ToList();
    }


    // ==========================================
    // QUERY 2 - MULTIPLE CONDITIONS
    // Goal: Find CS students having GPA > 8.5.
    // ==========================================

    public List<Student> FilterWithMultipleConditions()
    {
        var students = GetStudents();

        return students
            .Where(s => s.Department == "CS" && s.GPA > 8.5)
            .ToList();
    }


    // ==========================================
    // QUERY 3 - PROJECTION (Select)
    // Goal: Get only student names.
    // ==========================================

    public List<string> GetStudentNames()
    {
        var students = GetStudents();

        return students
            .Select(s => s.Name)
            .ToList();
    }


    // ==========================================
    // QUERY 4 - TRANSFORMATION (Select)
    // Goal: Create student summary.
    // ==========================================

    public List<StudentSummary> GetStudentSummary()
    {
        var students = GetStudents();

        return students
            .Select(s => new StudentSummary(
                s.Name.ToUpper(),
                s.GPA >= 8.5
            ))
            .ToList();
    }


    // ==========================================
    // QUERY 5 - SORTING (OrderBy / ThenBy)
    // Goal: Sort by department and GPA.
    // ==========================================

    public List<Student> SortStudents()
    {
        var students = GetStudents();

        return students
            .OrderBy(s => s.Department)
            .ThenByDescending(s => s.GPA)
            .ToList();
    }


    // ==========================================
    // QUERY 6 - PAGINATION (Skip / Take)
    // Goal: Skip first student and get next 2.
    // ==========================================

    public List<Student> Pagination()
    {
        var students = GetStudents();

        return students
            .OrderByDescending(s => s.GPA)
            .Skip(1)
            .Take(2)
            .ToList();
    }


    // ==========================================
    // QUERY 7 - FIRSTORDEFAULT
    // Goal: Get the first student.
    // ==========================================

    public Student? GetFirstStudent()
    {
        var students = GetStudents();

        return students.FirstOrDefault();
    }


    // ==========================================
    // QUERY 8 - SINGLEORDEFAULT
    // Goal: Find student with ID 2.
    // ==========================================

    public Student? UniqueIdLookUp()
    {
        var students = GetStudents();

        return students.SingleOrDefault(s => s.Id == 2);
    }


    // ==========================================
    // QUERY 9 - AGGREGATION
    // Goal: Count CS students, average GPA,
    // and highest GPA.
    // ==========================================

    public (int totalCsStudents,
            double averageGpa,
            double highestGpa) BasicCondition()
    {
        var students = GetStudents();

        var csStudents = students
            .Where(s => s.Department == "CS")
            .ToList();

        int totalCsStudents = csStudents.Count();

        double averageGpa = csStudents.Average(s => s.GPA);

        double highestGpa = csStudents.Max(s => s.GPA);

        return (
            totalCsStudents,
            averageGpa,
            highestGpa
        );
    }


    // ==========================================
    // QUERY 10 - ANY / ALL
    // Goal: Check if any student failed and
    // whether all students are adults.
    // ==========================================

    public (bool hasLowGpa, bool isAllAreAdults)
        CheckingConditions()
    {
        var students = GetStudents();

        bool hasLowGpa = students
            .Any(s => s.GPA < 7.0);

        bool isAllAreAdults = students
            .All(s => s.Age >= 18);

        return (hasLowGpa, isAllAreAdults);
    }


    // ==========================================
    // QUERY 11 - DISTINCT / SPREAD OPERATOR
    // Goal: Get all unique departments.
    // C# 12 collection expression: [..]
    // ==========================================

    public List<string> RemoveDuplicates()
    {
        var students = GetStudents();

        return
        [
            .. students
                .Select(s => s.Department)
                .Distinct()
        ];
    }


    // ==========================================
    // QUERY 12 - GROUPING / SPREAD OPERATOR
    // Goal: Group students by department and
    // calculate average GPA.
    // ==========================================

    public List<StudentGroupingData> GroupingData()
    {
        var students = GetStudents();

        return
        [
            .. students
                .GroupBy(s => s.Department)
                .Select(group => new StudentGroupingData(
                    group.Key,
                    group.Count(),
                    Convert.ToDecimal(
                        Math.Round(group.Average(s => s.GPA), 2)
                    )
                ))
        ];
    }


    // ==========================================
    // QUERY 13 - INNER JOIN / SPREAD OPERATOR
    // Goal: Find students with their courses.
    // ==========================================

    public List<StudentCourseData> GetStudentCourses()
    {
        var students = GetStudents();

        var enrollments = GetCourseEnrollments();

        return
        [
            .. students.Join(
                enrollments,
                student => student.Id,
                enrollment => enrollment.StudentId,
                (student, enrollment) =>
                    new StudentCourseData(
                        student.Name,
                        enrollment.CourseName
                    )
            )
        ];
    }
}


// ==========================================
// MODULE 3 - PROGRAM EXECUTION
// ==========================================

public class Program
{
    static void Main()
    {
        var studentService = new StudentService();


        // QUERY 1 - FILTER

        Console.WriteLine("\n===== QUERY 1: FILTER =====");

        var csStudents = studentService.FilterStudents();

        foreach (var student in csStudents)
        {
            Console.WriteLine(
                $"{student.Name} - {student.Department}"
            );
        }


        // QUERY 2 - MULTIPLE CONDITIONS

        Console.WriteLine("\n===== QUERY 2: MULTIPLE CONDITIONS =====");

        var filteredStudents =
            studentService.FilterWithMultipleConditions();

        foreach (var student in filteredStudents)
        {
            Console.WriteLine(
                $"{student.Name} - GPA: {student.GPA}"
            );
        }


        // QUERY 3 - SELECT

        Console.WriteLine("\n===== QUERY 3: SELECT =====");

        foreach (var name in studentService.GetStudentNames())
        {
            Console.WriteLine(name);
        }


        // QUERY 4 - STUDENT SUMMARY

        Console.WriteLine("\n===== QUERY 4: STUDENT SUMMARY =====");

        foreach (var summary in studentService.GetStudentSummary())
        {
            Console.WriteLine(
                $"{summary.FullName} - Honors: {summary.IsHonors}"
            );
        }


        // QUERY 5 - SORTING

        Console.WriteLine("\n===== QUERY 5: SORTING =====");

        foreach (var student in studentService.SortStudents())
        {
            Console.WriteLine(
                $"{student.Name} - {student.Department} - GPA: {student.GPA}"
            );
        }


        // QUERY 6 - PAGINATION

        Console.WriteLine("\n===== QUERY 6: PAGINATION =====");

        foreach (var student in studentService.Pagination())
        {
            Console.WriteLine(
                $"{student.Name} - GPA: {student.GPA}"
            );
        }


        // QUERY 7 - FIRSTORDEFAULT

        Console.WriteLine("\n===== QUERY 7: FIRST STUDENT =====");

        var firstStudent = studentService.GetFirstStudent();

        Console.WriteLine(firstStudent);


        // QUERY 8 - SINGLEORDEFAULT

        Console.WriteLine("\n===== QUERY 8: SINGLEORDEFAULT =====");

        var uniqueStudent = studentService.UniqueIdLookUp();

        Console.WriteLine(uniqueStudent);


        // QUERY 9 - AGGREGATION

        Console.WriteLine("\n===== QUERY 9: AGGREGATION =====");

        var result = studentService.BasicCondition();

        Console.WriteLine(
            $"Total CS Students: {result.totalCsStudents}"
        );

        Console.WriteLine(
            $"Average GPA: {result.averageGpa:F2}"
        );

        Console.WriteLine(
            $"Highest GPA: {result.highestGpa}"
        );


        // QUERY 10 - ANY / ALL

        Console.WriteLine("\n===== QUERY 10: ANY AND ALL =====");

        var conditions = studentService.CheckingConditions();

        Console.WriteLine(
            $"Any Low GPA: {conditions.hasLowGpa}"
        );

        Console.WriteLine(
            $"All Are Adults: {conditions.isAllAreAdults}"
        );


        // QUERY 11 - DISTINCT

        Console.WriteLine("\n===== QUERY 11: DISTINCT =====");

        foreach (var department in studentService.RemoveDuplicates())
        {
            Console.WriteLine(department);
        }


        // QUERY 12 - GROUPBY

        Console.WriteLine("\n===== QUERY 12: GROUPING =====");

        foreach (var group in studentService.GroupingData())
        {
            Console.WriteLine(
                $"{group.Department} | " +
                $"Students: {group.TotalStudents} | " +
                $"Average GPA: {group.AverageGPA}"
            );
        }


        // QUERY 13 - INNER JOIN

        Console.WriteLine("\n===== QUERY 13: INNER JOIN =====");

        foreach (var item in studentService.GetStudentCourses())
        {
            Console.WriteLine(
                $"{item.StudentName} - {item.CourseName}"
            );
        }


        Console.WriteLine("\n===== ALL QUERIES EXECUTED =====");
    }
}




/// <summary>
/// Query 15 - Flattening Nested Collections (SelectMany)
/// </summary>
/// <returns>List of unique string</returns>
public List<string> FlattingNestedCollections()
{
    var studentSkills = new List<(string Name, List<string> Skills)>
        {
            ("Aarav", new() { "C#", "SQL" }),
            ("Priya", new() { "Python", "C#", "Docker" })
        };

    // Flattens List<List<string>> into IEnumerable<string> -> ["C#", "SQL", "Python", "Docker"]
    return [.. studentSkills.SelectMany(s => s.Skills).Distinct()];
}