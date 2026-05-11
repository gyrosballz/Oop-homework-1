using StudentManagementSystem.Interfaces;

namespace StudentManagementSystem.Models;

public class Teacher : Person, IPrintable
{
    public string Subject { get; set; }

    public Teacher(int id, string firstName, string lastName, string subject)
        : base(id, firstName, lastName)
    {
        Subject = subject;
    }

    public void Print()
    {
        Console.WriteLine($"Teacher #{Id}: {FullName} (Subject: {Subject})");
    }
}
