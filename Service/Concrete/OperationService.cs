using Lesson_9___Homework.Database.Concrete;
using Lesson_9___Homework.Models.Concrete;
using Lesson_9___Homework.Service.Abstract;
using Lesson_9___Homework.Service.Interface;

namespace Lesson_9___Homework.Service.Concrete;

internal class OperationService : BaseService, IOperationService
{
    public OperationService(BankDB bankDB) : base(bankDB) { }


    public void Add(Operation obj)
    {
        throw new NotImplementedException();
    }

    public void DeleteByID(Guid id)
    {
        throw new NotImplementedException();
    }

    public List<Operation> GetAll()
    {
        throw new NotImplementedException();
    }

    public void Update(Operation obj)
    {
        throw new NotImplementedException();
    }
}
