using Lesson_9___Homework.Database.Concrete;
using Lesson_9___Homework.Models.Concrete;
using Lesson_9___Homework.Service.Abstract;
using Lesson_9___Homework.Service.Interface;

namespace Lesson_9___Homework.Service.Concrete;

internal class CreditService : BaseService, ICreditService
{
    public CreditService(BankDB bankDB) : base(bankDB) { }

    public void Add(Credit obj)
    {
        base._bank.Credits.Add(obj);
        _bank.SaveCredits();
    }

    public void DeleteByID(Guid id)
    {
        Console.WriteLine("Operation is not exist");
    }

    public List<Credit> GetAll()
    {
        _bank.LoadCredits();
        return base._bank.Credits;
    }

    public void Update(Credit obj)
    {
        Console.WriteLine("Operation is not exist");
    }
}
