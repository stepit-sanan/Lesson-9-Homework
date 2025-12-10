using Lesson_9___Homework.Enums;

namespace Lesson_9___Homework.Models.Concrete;

internal class Account
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public StaffType StaffType { get; set; } = StaffType.None;
}
