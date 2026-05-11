using StudentManagementSystem.Interfaces;

namespace StudentManagementSystem.Models;

public class Course : IPrintable
{
    public int Id { get; set; }
    public string Title { get; set; }
    public Teacher Teacher { get; set; }
    public List<Student> Students { get; } = new();

    public Course(int id, string title, Teacher teacher)
    {
        Id = id;
        Title = title;
        Teacher = teacher;
    }

    public void Print()
    {
        Console.WriteLine($"Course #{Id}: {Title}");
        Console.WriteLine($"  Teacher: {Teacher.FullName}");
        Console.WriteLine($"  Students: {(Students.Count == 0 ? "(none)" : string.Join(", ", Students.Select(s => s.FullName)))}");
    }
}
