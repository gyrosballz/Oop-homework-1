namespace StudentManagementSystem.Exceptions;

public class InvalidGradeException : Exception
{
    public double Value { get; }

    public InvalidGradeException(double value)
        : base($"Grade value {value} is invalid. Grades must be between 0 and 100.")
    {
        Value = value;
    }
}
