using StudentManagementSystem.Models;

namespace StudentManagementSystem.Interfaces;

public interface IGradingService
{
    void AddGrade(int studentId, int courseId, double value);
    double GetAverageGrade(int studentId);
    IReadOnlyList<Grade> GetGradesForStudent(int studentId);
}
