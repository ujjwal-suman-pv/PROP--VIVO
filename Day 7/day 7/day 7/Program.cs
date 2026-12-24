
using System;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.X509Certificates;
//using static StudentService;

public class Program
{
    static void Main()
    {
        var studentService = new StudentService();
        // Query 1 - Filter -
        // Goal: Find all Computer Science students.
        studentService.CheckingConditions();

    }
}

public class StudentService
{
    //In C#, a record is a special reference type (introduced in C# 9) 
    // designed primarily for storing immutable data with built-in value-based equality.
    // using a record saved us from writing 20+ lines of boilerplate class code just to 
    // hold student data.

    // Define a temp DTOs
    public record Student(int Id, string Name, string Department, int Age, double GPA);
    public record CourseEnrollment(int StudentId, string CourseName);

    public List<Student> GetStudents()
    {
        return
        [
            new(1, "Aarav",   "CS",   20, 8.9),
            new(2, "Priya",   "CS",   21, 9.4),
            new(3, "Rohan",   "ECE",  22, 7.2),
            new(4, "Ananya",  "MECH", 20, 8.1),
            new(5, "Vikram",  "CS",   23, 6.5),
            new(6, "Neha",    "ECE",  21, 8.9),
            new(7, "Kabir",   "MECH", 22, 7.8)
        ];
    }

    public List<CourseEnrollment> GetCourseEnrollments()
    {
        return new List<CourseEnrollment>
        {
            new(1, "Data Structures"),
            new(1, "Operating Systems"),
            new(2, "AI & ML"),
            new(3, "Digital Circuits"),
            new(6, "Embedded Systems")
        };
    }

    //public List<Student> FilterData()
    //{
    //var students = GetStudents();
    //var csStudents = students.Where(s => s.Department == "CSA");
    //var csStudents = students.Where(s => s.Department == "CS" && s.GPA > 8.5);
    //var names = students.Select(s => s.Name);
    // var summaries = students.Select(s => new 
    // { 
    //     FullName = s.Name.ToUpper(), 
    //     IsHonors = s.GPA >= 8.5 
    // }).ToList();
    //return csStudents.ToList();
    // var sortedByDept = students.OrderBy(s => s.Department)
    //                            .ThenByDescending(s => s.GPA);


    /// Test summary
    /// </summary>
    /// <param name="firstNumber">Any number</param>
    /// <returns>List of students</returns>
    //public List<Student> Pagination()
    //{
    //    return [.. students.OrderByDescending(s => s.GPA)
    //                   .Skip(1)
    //                   .Take(2)];
    //}


    //    public Student? GetFirstStudent()
    //{
    //    var students = GetStudents();

    //    return students.First();


//    //}



//    //    public Student? UniqueIdLookUp()
//    //{
//    //    return Student.SingleOrDefault(s => s.Id == 2);
//    //}

//    //return new List<Student>();
//    //}


//    /// Query 10 - Checking Conditions (Any and All)
//    /// Goal: Check if any student failed (GPA < 7.0) and whether all students are adults.
//    /// </summary>
//    /// <returns>Tuple values</returns>
//    public (bool hasLowGpa, bool isAllAreAdults) CheckingConditions()
//    {
//        var students = GetStudents();
//        bool hasLowGpa = students.Any(s => s.GPA < 7.0);        // true
//        bool isAllAreAdults = students.All(s => s.Age >= 18);   // true

//        return (hasLowGpa, isAllAreAdults);
//    }
//    public (int totalCsStudents, double averageGpa, double highest gpa) BasicCondition()
//    {


//        var students = GetStudents();

//        int csCount = StudentService.Count(s => s.Departe, em) }

//    /// <summary>
//    /// Query 12 - Remove Duplicates (Distinct / DistinctBy)
//    /// Goal: List all unique departments offered.
//    /// </summary>
//    public List<string> RemoveDuplicates()
//    {
//        return [.. students.Select(s => s.Department).Distinct()];
//        // Or in modern .NET: 
//        // return students.DistinctBy(s => s.Department);       
//    }
//    /// <summary>
//    /// Query 13 - Grouping Data (GroupBy)
//    /// Goal: Group students by department and calculate the average GPA per department.
//    /// </summary>
//    /// <returns></returns>
//    public List<StudentGroupingData> GroupingData()
//    {
//        return [.. students.GroupBy(s => s.Department)
//                           .Select(group => new StudentGroupingData(
//                                group.Key,
//                                group.Count(),
//                                Convert.ToDecimal(Math.Round(group.Average(s => s.GPA), 2))
//                           ))];
//    }

//}
////}




