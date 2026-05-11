using StudentManagementSystem.Interfaces;

namespace StudentManagementSystem.Models;

public class Student : Person, IPrintable
{
    public List<Course> Courses { get; } = new();
    public List<Grade> Grades { get; } = new();

    public Student(int id, string firstName, string lastName)
        : base(id, firstName, lastName) { }

    public double GetAverageGrade()
    {
        if (Grades.Count == 0) return 0.0;
        return Grades.Average(g => g.Value);
    }

    public void Print()
    {
        Console.WriteLine($"Student #{Id}: {FullName}");
        Console.WriteLine($"  Courses: {(Courses.Count == 0 ? "(none)" : string.Join(", ", Courses.Select(c => c.Title)))}");

        if (Grades.Count == 0)
        {
            Console.WriteLine("  Grades:  (none)");
        }
        else
        {
            Console.WriteLine("  Grades:");
            foreach (var grade in Grades)
                Console.WriteLine($"    - {grade.CourseTitle}: {grade.Value}");
            Console.WriteLine($"  Average: {GetAverageGrade():F2}");
        }
    }
}
