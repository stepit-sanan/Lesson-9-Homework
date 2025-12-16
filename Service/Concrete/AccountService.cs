using Lesson_9___Homework.Database.Concrete;
using Lesson_9___Homework.Models.Concrete;
using Lesson_9___Homework.Service.Abstract;
using Lesson_9___Homework.Service.Interface;

namespace Lesson_9___Homework.Service.Concrete;

internal class AccountService : BaseService, IAccountService
{
    public AccountService(BankDB bankDB) : base(bankDB) { }

    public void Add(Account obj)
    {
        base._bank.Accounts.Add(obj);
        _bank.SaveAccounts();
    }

    public void DeleteByID(Guid id)
    {
        Console.WriteLine("Process is not exist");
    }

    public List<Account> GetAll()
    {
        _bank.LoadAccounts();
        return base._bank.Accounts;
    }

    public void Update(Account obj)
    {
        Console.WriteLine("Process is not exist");
    }

    public Account? GetByUsernameAndPassword(string username, string password)
    {
        _bank.LoadAccounts();
        return base._bank.Accounts.FirstOrDefault(a => a.Username == username && a.Password == password);
    }
}
