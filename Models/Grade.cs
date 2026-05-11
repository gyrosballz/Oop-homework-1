namespace StudentManagementSystem.Models;

public class Grade
{
    public int StudentId { get; set; }
    public int CourseId { get; set; }
    public string CourseTitle { get; set; }
    public double Value { get; set; }
    public DateTime DateAssigned { get; set; }

    public Grade(int studentId, int courseId, string courseTitle, double value)
    {
        StudentId = studentId;
        CourseId = courseId;
        CourseTitle = courseTitle;
        Value = value;
        DateAssigned = DateTime.Now;
    }
}
