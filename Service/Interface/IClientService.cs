using Lesson_9___Homework.Models.Concrete;
using Lesson_9___Homework.Service.Abstract;

namespace Lesson_9___Homework.Service.Interface;

internal interface IClientService : IService<Client>
{
    Client GetByIndex(int index);
}
