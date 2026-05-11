namespace StudentManagementSystem.Exceptions;

public class CourseNotFoundException : Exception
{
    public int CourseId { get; }

    public CourseNotFoundException(int courseId)
        : base($"Course with id {courseId} was not found.")
    {
        CourseId = courseId;
    }
}
