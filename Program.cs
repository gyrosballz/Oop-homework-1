using StudentManagementSystem.Exceptions;
using StudentManagementSystem.Models;
using StudentManagementSystem.Services;

namespace StudentManagementSystem;

public class Program
{
    public static void Main()
    {
        var studentService = new StudentService();
        var courseService = new CourseService();
        var gradingService = new GradingService(studentService, courseService);

        // 1. Create sample students
        var alice = new Student(1, "Alice", "Johnson");
        var bob = new Student(2, "Bob", "Smith");
        var carol = new Student(3, "Carol", "Davis");

        studentService.AddStudent(alice);
        studentService.AddStudent(bob);
        studentService.AddStudent(carol);

        // 2. Create sample teachers
        var mrAnderson = new Teacher(101, "John", "Anderson", "Mathematics");
        var mrsBrown = new Teacher(102, "Emily", "Brown", "Programming");

        // 3. Create sample courses
        var math = new Course(201, "Algebra I", mrAnderson);
        var csharp = new Course(202, "Intro to C#", mrsBrown);

        courseService.AddCourse(math);
        courseService.AddCourse(csharp);

        // 4. Assign students to courses
        courseService.AssignStudentToCourse(alice, math.Id);
        courseService.AssignStudentToCourse(alice, csharp.Id);
        courseService.AssignStudentToCourse(bob, math.Id);
        courseService.AssignStudentToCourse(carol, csharp.Id);

        // 5. Add grades
        gradingService.AddGrade(alice.Id, math.Id, 92);
        gradingService.AddGrade(alice.Id, csharp.Id, 88);
        gradingService.AddGrade(bob.Id, math.Id, 74);
        gradingService.AddGrade(carol.Id, csharp.Id, 95);

        // 6. Print everything
        Console.WriteLine();
        mrAnderson.Print();
        mrsBrown.Print();
        Console.WriteLine();

        courseService.PrintAll();
        Console.WriteLine();

        studentService.PrintAll();
        Console.WriteLine();

        // 7. Show average for one student explicitly
        Console.WriteLine($"Alice's average grade: {gradingService.GetAverageGrade(alice.Id):F2}");
        Console.WriteLine();

        // 8. Demonstrate error handling with custom exceptions
        Console.WriteLine("=== Error handling demo ===");

        try
        {
            gradingService.AddGrade(alice.Id, math.Id, 150); // invalid grade
        }
        catch (InvalidGradeException ex)
        {
            Console.WriteLine($"Caught InvalidGradeException: {ex.Message}");
        }

        try
        {
            studentService.GetStudent(999); // missing student
        }
        catch (StudentNotFoundException ex)
        {
            Console.WriteLine($"Caught StudentNotFoundException: {ex.Message}");
        }

        try
        {
            courseService.GetCourse(999); // missing course
        }
        catch (CourseNotFoundException ex)
        {
            Console.WriteLine($"Caught CourseNotFoundException: {ex.Message}");
        }
    }
}
