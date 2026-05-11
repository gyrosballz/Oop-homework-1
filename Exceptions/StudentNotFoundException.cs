namespace StudentManagementSystem.Exceptions;

public class StudentNotFoundException : Exception
{
    public int StudentId { get; }

    public StudentNotFoundException(int studentId)
        : base($"Student with id {studentId} was not found.")
    {
        StudentId = studentId;
    }
}
