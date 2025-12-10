using Lesson_9___Homework.Models.Abstract;

namespace Lesson_9___Homework.Models.Concrete;

internal class Client : Person
{
    public string LiveAddress { get; set; } = string.Empty;
    public string WorkAddress { get; set; } = string.Empty; 
}
