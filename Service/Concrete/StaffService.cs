using Lesson_9___Homework.Database;
using Lesson_9___Homework.Models.Abstract;
using Lesson_9___Homework.Service.Abstract;
using Lesson_9___Homework.Service.Interface;

namespace Lesson_9___Homework.Service.Concrete;

internal class StaffService : BaseService, IStaffService
{
    public StaffService(BankDB bankDB) : base(bankDB) { }


    public void Add(Staff obj)
    {
        base._bank.Staffs.Add(obj);
    }

    public void DeleteByID(Guid id)
    {
        Console.WriteLine("Operation is not exist.");
    }

    public List<Staff> GetAll()
    {
        return base._bank.Staffs;
    }

    public void Update(Staff obj)
    {
        Console.WriteLine("Operation is not exist.");
    }

    public double TotalSalary()
    {
        return base._bank.Staffs.Sum(s => s.Salary);
    }
}
