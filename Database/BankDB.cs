using Lesson_9___Homework.Models.Abstract;
using Lesson_9___Homework.Models.Concrete;

namespace Lesson_9___Homework.Database;

internal class BankDB
{
    public double Percent { get; set; } = 0.14; //kreditlere tetbiq edilecek faiz miqdari

    public List<Staff> Staffs { get; set; } = new List<Staff>();
    public List<Client> Clients { get; set; } = new List<Client>();
    public List<Credit> Credits { get; set; } = new List<Credit>();
    public List<Operation> Operations { get; set; } = new List<Operation>();
    public List<Account> Accounts { get; set; } = new List<Account>();
}
