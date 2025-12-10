using Lesson_9___Homework.Models.Concrete;
using Lesson_9___Homework.Service.Abstract;

namespace Lesson_9___Homework.Service.Interface;

internal interface IAccountService : IService<Account>
{
    Account? GetByUsernameAndPassword(string username, string password);
}
