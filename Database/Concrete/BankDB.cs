using Lesson_9___Homework.DataAccess.Concrete;
using Lesson_9___Homework.Database.Interface;
using Lesson_9___Homework.Models.Abstract;
using Lesson_9___Homework.Models.Concrete;

namespace Lesson_9___Homework.Database.Concrete;

internal class BankDB : IBankDB
{
    public double Percent { get; set; } = 0.14; //kreditlere tetbiq edilecek faiz miqdari

    //Database table List
    public List<Staff> Staffs { get; set; } = new List<Staff>();
    public List<Client> Clients { get; set; } = new List<Client>();
    public List<Credit> Credits { get; set; } = new List<Credit>();
    public List<Operation> Operations { get; set; } = new List<Operation>();
    public List<Account> Accounts { get; set; } = new List<Account>();

    //Database table Json
    private readonly JsonFileService<Staff> _staffJson;
    private readonly JsonFileService<Client> _clientJson;
    private readonly JsonFileService<Credit> _creditJson;
    private readonly JsonFileService<Operation> _operationJson;
    private readonly JsonFileService<Account> _accountJson;

    public BankDB()
    {
        _staffJson = new JsonFileService<Staff>("staffs.json");
        _clientJson = new JsonFileService<Client>("clients.json");
        _creditJson = new JsonFileService<Credit>("credits.json");
        _operationJson = new JsonFileService<Operation>("operations.json");
        _accountJson = new JsonFileService<Account>("accounts.json");
    }

    ////////////////////////////////////////////////////////////////////////

    public void LoadDatas()
    //Bu metod cagrildigi zaman database butovlukle C# -a yuklenir
    //Normalda ise tek tek yuklemek - ehtiyac oldugu teqdirde yuklemek lazimdi
    {
        Staffs = _staffJson.LoadData();
        Clients = _clientJson.LoadData();
        Credits = _creditJson.LoadData();
        Operations = _operationJson.LoadData();
        Accounts = _accountJson.LoadData();
    }

    public void SaveDatas()
    //Bu metod cagrildigi zaman butun melumatlar (deyismeyenler de) database-e save olunur
    //Normalda ise tek tek save etmek - ehtiyac oldugu teqdirde save etmek lazimdi
    {
        _staffJson.SaveDatas(Staffs);
        _clientJson.SaveDatas(Clients);
        _creditJson.SaveDatas(Credits);
        _operationJson.SaveDatas(Operations);
        _accountJson.SaveDatas(Accounts);
    }

    ////////////////////////////////////////////////////////////////////////

    public void LoadStaffs() => Staffs = _staffJson.LoadData();
    public void LoadClients() => Clients = _clientJson.LoadData();
    public void LoadCredits() => Credits = _creditJson.LoadData();
    public void LoadOperations() => Operations = _operationJson.LoadData();
    public void LoadAccounts() => Accounts = _accountJson.LoadData();

    public void SaveStaffs() => _staffJson.SaveDatas(Staffs);
    public void SaveClients() => _clientJson.SaveDatas(Clients);
    public void SaveCredits() => _creditJson.SaveDatas(Credits);
    public void SaveOperations() => _operationJson.SaveDatas(Operations);
    public void SaveAccounts() => _accountJson.SaveDatas(Accounts);
}
