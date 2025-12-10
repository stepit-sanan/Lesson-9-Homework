using Lesson_9___Homework.Models.Interface;

namespace Lesson_9___Homework.Models.Abstract;

internal abstract class Person : IPerson
{
    public string Name { get; set; } = string.Empty;
    public string Surname { get; set; } = string.Empty;
    public int Age { get; set; } = 0;

    public string GetFullname() => $"{Name} {Surname}";
}
