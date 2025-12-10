using Lesson_9___Homework.Models.Abstract;
using Lesson_9___Homework.Service.Abstract;

namespace Lesson_9___Homework.Service.Interface;

internal interface IStaffService : IService<Staff>
{
    double TotalSalary();
}
