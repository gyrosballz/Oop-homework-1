using StudentManagementSystem.Exceptions;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Services;

public class CourseService
{
    private readonly List<Course> _courses = new();

    public void AddCourse(Course course) => _courses.Add(course);

    public Course GetCourse(int id)
    {
        var course = _courses.FirstOrDefault(c => c.Id == id);
        if (course is null)
            throw new CourseNotFoundException(id);
        return course;
    }

    public IReadOnlyList<Course> GetAll() => _courses;

    public void AssignStudentToCourse(Student student, int courseId)
    {
        var course = GetCourse(courseId);
        if (!course.Students.Contains(student))
            course.Students.Add(student);
        if (!student.Courses.Contains(course))
            student.Courses.Add(course);
    }

    public void PrintAll()
    {
        Console.WriteLine("=== All Courses ===");
        foreach (var c in _courses)
            c.Print();
    }
}
