using StudentManagementSystem.Exceptions;
using StudentManagementSystem.Interfaces;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Services;

public class GradingService : IGradingService
{
    private readonly StudentService _studentService;
    private readonly CourseService _courseService;

    public GradingService(StudentService studentService, CourseService courseService)
    {
        _studentService = studentService;
        _courseService = courseService;
    }

    public void AddGrade(int studentId, int courseId, double value)
    {
        if (value < 0 || value > 100)
            throw new InvalidGradeException(value);

        var student = _studentService.GetStudent(studentId);
        var course = _courseService.GetCourse(courseId);

        var grade = new Grade(student.Id, course.Id, course.Title, value);
        student.Grades.Add(grade);
    }

    public double GetAverageGrade(int studentId)
    {
        var student = _studentService.GetStudent(studentId);
        return student.GetAverageGrade();
    }

    public IReadOnlyList<Grade> GetGradesForStudent(int studentId)
    {
        var student = _studentService.GetStudent(studentId);
        return student.Grades;
    }
}
