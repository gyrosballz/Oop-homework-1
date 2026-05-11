# Student Management System

A C# console application that manages students, teachers, courses, and grades.

## Structure

- `Models/` — `Person`, `Student`, `Teacher`, `Course`, `Grade`
- `Interfaces/` — `IPrintable`, `IGradingService`
- `Services/` — `StudentService`, `CourseService`, `GradingService`
- `Exceptions/` — `StudentNotFoundException`, `CourseNotFoundException`, `InvalidGradeException`
- `Program.cs` — demo that creates sample data, assigns students to courses, adds grades, calculates averages, and shows custom exception handling.

## Run

```bash
dotnet run
```
