using StudentManagementSystem.Exceptions;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Services;

public class StudentService
{
    private readonly List<Student> _students = new();

    public void AddStudent(Student student) => _students.Add(student);

    public Student GetStudent(int id)
    {
        var student = _students.FirstOrDefault(s => s.Id == id);
        if (student is null)
            throw new StudentNotFoundException(id);
        return student;
    }

    public IReadOnlyList<Student> GetAll() => _students;

    public void PrintAll()
    {
        Console.WriteLine("=== All Students ===");
        foreach (var s in _students)
            s.Print();
    }
}
