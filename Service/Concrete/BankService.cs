using Lesson_9___Homework.Database.Concrete;
using Lesson_9___Homework.Service.Abstract;
using Lesson_9___Homework.Service.Interface;

namespace Lesson_9___Homework.Service.Concrete;

internal class BankService : BaseService, IBankService
{
    public BankService(BankDB bankDB) : base(bankDB) { }

    public void UpdatePercent(double percent)
    {
        base._bank.Percent = percent;
    }

    public double GetPercent()
    {
        return base._bank.Percent;
    }

    public void SaveAllChanges() //Init prosesinde istifade edirem
    {
        base._bank.SaveDatas();
    }
}
