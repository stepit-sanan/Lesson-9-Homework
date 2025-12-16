using Lesson_9___Homework.Models.Abstract;
using Lesson_9___Homework.Models.Concrete;

namespace Lesson_9___Homework.Common;

internal static class ProgramInitializer
{
    public static void InitProgram(UnitOfWork.Concrete.UnitOfWork unitOfWork)
    {
        //New account
        Account newAccount1 = new()
        {
            Username = "ceo",
            Password = "ceo",
            StaffType = Enums.StaffType.CEO
        };

        Account newAccount2 = new()
        {
            Username = "man",
            Password = "man",
            StaffType = Enums.StaffType.Manager
        };

        Account newAccount3 = new()
        {
            Username = "work",
            Password = "work",
            StaffType = Enums.StaffType.Worker
        };

        unitOfWork.AccountService.Add(newAccount1);
        unitOfWork.AccountService.Add(newAccount2);
        unitOfWork.AccountService.Add(newAccount3);

        //Employees
        Staff staff1 = new Worker()
        {
            Name = "Sanan",
            Surname = "Gambarov",
            Age = 29,
            Salary = 500,
            Position = "HR",
            StartTime = new TimeOnly(9, 0),
            EndTime = new TimeOnly(6, 0)
        };
        Staff staff2 = new Worker()
        {
            Name = "Kamran",
            Surname = "Aliyev",
            Age = 29,
            Salary = 750,
            Position = "HR",
            StartTime = new TimeOnly(9, 0),
            EndTime = new TimeOnly(6, 0)
        };

        unitOfWork.StaffService.Add(staff1);
        unitOfWork.StaffService.Add(staff2);

        //Clients
        Client client1 = new()
        {
            Name = "Kamran",
            Surname = "Piriyev",
            Age = 29,
            LiveAddress = "Xetai",
            WorkAddress = "Dernegul"
        };

        unitOfWork.ClientService.Add(client1);



        unitOfWork.BankService.SaveAllChanges();
    }
}
