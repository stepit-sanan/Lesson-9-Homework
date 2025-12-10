using Lesson_9___Homework.Database;
using Lesson_9___Homework.Models.Concrete;
using Lesson_9___Homework.Service.Abstract;
using Lesson_9___Homework.Service.Interface;

namespace Lesson_9___Homework.Service.Concrete;

internal class ClientService : BaseService, IClientService
{
    public ClientService(BankDB bankDB) : base(bankDB) { }

    public void Add(Client obj)
    {
        base._bank.Clients.Add(obj);
    }

    public void DeleteByID(Guid id)
    {
        Console.WriteLine("Operation is not exist");
    }

    public List<Client> GetAll()
    {
        return base._bank.Clients;
    }

    public Client GetByIndex(int index)
    {
        return base._bank.Clients[index];
    }

    public void Update(Client obj)
    {
        Console.WriteLine("Operation is not exist");
    }
}
