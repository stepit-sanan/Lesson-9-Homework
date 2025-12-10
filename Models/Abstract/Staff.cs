using Lesson_9___Homework.Enums;

namespace Lesson_9___Homework.Models.Abstract;

internal abstract class Staff : Person
{
    public string Position { get; set; } = string.Empty;
    public TimeOnly StartTime { get; set; } = TimeOnly.FromDateTime(DateTime.Now);
    public TimeOnly EndTime { get; set; } = TimeOnly.FromDateTime(DateTime.Now);
    public double Salary { get; set; } = 0;
}
