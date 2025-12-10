using Lesson_9___Homework.Service.Interface;

namespace Lesson_9___Homework.UnitOfWork.Interface;

internal interface IUnitOfwork
{
    IAccountService AccountService { get; }
    IStaffService StaffService { get; }
    IClientService ClientService { get; }
    ICreditService CreditService { get; }
    IOperationService OperationService { get; }
    IBankService BankService { get; }
}
