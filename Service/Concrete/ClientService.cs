using Lesson_9___Homework.Database.Concrete;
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
        _bank.SaveClients();
    }

    public void DeleteByID(Guid id)
    {
        Console.WriteLine("Operation is not exist");
    }

    public List<Client> GetAll()
    {
        _bank.LoadClients();
        return base._bank.Clients;
    }

    public Client GetByIndex(int index)
    {
        _bank.LoadClients();
        return base._bank.Clients[index];
    }

    public void Update(Client obj)
    {
        Console.WriteLine("Operation is not exist");
    }
}
