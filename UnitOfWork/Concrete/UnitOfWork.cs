using Lesson_9___Homework.Database.Concrete;
using Lesson_9___Homework.Service.Concrete;
using Lesson_9___Homework.Service.Interface;
using Lesson_9___Homework.UnitOfWork.Interface;

namespace Lesson_9___Homework.UnitOfWork.Concrete;

internal class UnitOfWork : IUnitOfwork
{

    private readonly BankDB _bankDB;
    public UnitOfWork()
    {
        _bankDB = new BankDB();
    }

    public IAccountService AccountService => new AccountService(_bankDB);

    public IStaffService StaffService => new StaffService(_bankDB);

    public IClientService ClientService => new ClientService(_bankDB);

    public ICreditService CreditService => new CreditService(_bankDB);

    public IOperationService OperationService => new OperationService(_bankDB);

    public IBankService BankService => new BankService(_bankDB);
}
