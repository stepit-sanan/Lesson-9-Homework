using Lesson_9___Homework.Database;

namespace Lesson_9___Homework.Service.Abstract;

internal abstract class BaseService
{
    protected readonly BankDB _bank;
    public BaseService(BankDB bankdb)
    {
        _bank = bankdb;
    }
}
