using Lesson_9___Homework.Common;
using Lesson_9___Homework.Enums;
using Lesson_9___Homework.Models.Abstract;
using Lesson_9___Homework.Models.Concrete;
using Lesson_9___Homework.UnitOfWork.Concrete;

UnitOfWork unitOfWork = new();
//ProgramInitializer.InitProgram(unitOfWork); //ilk defe program aktiv edildikde ve ya program sifirlanmaq lazim olduqda bu kod istifade edilir

int menuSelection = 0;
bool program = true;

//main
while (program)
{
    Console.WriteLine("\tBank Management System\n\n");

    Menu.Menu1();
    menuSelection = int.Parse(Console.ReadLine());
    Console.Clear();

    Console.WriteLine("\tBank Management System\n\n");

    if (menuSelection == 1) // log in - ok
    {
        Console.Write("Username: ");
        string username = Console.ReadLine();
        Console.Write("Password: ");
        string password = Console.ReadLine();

        var account = unitOfWork.AccountService.GetByUsernameAndPassword(username, password);

        if (account != null) // account tapilsa
        {
            bool loginProgram = true;

            while (loginProgram)
            {
                Console.Clear();
                Console.WriteLine("\tBank Management System\n\n");

                //account novune esasen prosesler bolgusu edilir
                if (account.StaffType == StaffType.CEO) //Ceo - ok
                {
                    Menu.Menu2();
                    menuSelection = int.Parse(Console.ReadLine());
                    Console.Clear();
                    Console.WriteLine("\tBank Management System\n\n");

                    if (menuSelection == 1) //Change percent - ok
                    {
                        double currentPercentage = unitOfWork.BankService.GetPercent();
                        Console.WriteLine($"Current credit percentage: {Math.Round(currentPercentage * 100, 2)}%");
                        Console.Write("New: ");
                        double newPercentage = double.Parse(Console.ReadLine());

                        unitOfWork.BankService.UpdatePercent(newPercentage / 100);

                        Console.WriteLine("\nUpdated\n");
                        Thread.Sleep(1000);
                    }
                    else if (menuSelection == 2) //Hire an employee - ok
                    {
                        Console.Write("Name: ");
                        string name = Console.ReadLine();
                        Console.Write("Surname: ");
                        string surname = Console.ReadLine();
                        Console.Write("Age: ");
                        int age = int.Parse(Console.ReadLine());
                        Console.Write("Salary: ");
                        double salary = double.Parse(Console.ReadLine());
                        Console.Write("Position: ");
                        string position = Console.ReadLine();
                        Console.Write("StartTime (Hour): ");
                        int sthour = int.Parse(Console.ReadLine());
                        Console.Write("EndTime (Hour): ");
                        int stend = int.Parse(Console.ReadLine());
                        Console.Write("Staff type (1-Ceo, 2-Manager, 3-Worker): ");
                        int staffType = int.Parse(Console.ReadLine());

                        if (staffType == 1) //ceo - ok
                        {
                            Staff staff = new Ceo()
                            {
                                Name = name,
                                Surname = surname,
                                Age = age,
                                Salary = salary,
                                Position = position,
                                StartTime = new TimeOnly(sthour, 0),
                                EndTime = new TimeOnly(stend, 0)
                            };

                            unitOfWork.StaffService.Add(staff);
                            Console.WriteLine("\nCeo added\n");
                            Thread.Sleep(1000);
                        }
                        else if (staffType == 2) //manager - ok
                        {
                            Staff staff = new Manager()
                            {
                                Name = name,
                                Surname = surname,
                                Age = age,
                                Salary = salary,
                                Position = position,
                                StartTime = new TimeOnly(sthour, 0),
                                EndTime = new TimeOnly(stend, 0)
                            };

                            unitOfWork.StaffService.Add(staff);
                            Console.WriteLine("\nManager added\n");
                            Thread.Sleep(1000);
                        }
                        else if (staffType == 3) //Worker - ok
                        {
                            Staff staff = new Worker()
                            {
                                Name = name,
                                Surname = surname,
                                Age = age,
                                Salary = salary,
                                Position = position,
                                StartTime = new TimeOnly(sthour, 0),
                                EndTime = new TimeOnly(stend, 0)
                            };

                            unitOfWork.StaffService.Add(staff);
                            Console.WriteLine("\nWorker added\n");
                            Thread.Sleep(1000);
                        }

                    }
                    else if (menuSelection == 3) //exit - ok
                    {
                        loginProgram = false;
                    }
                }
                else if (account.StaffType == StaffType.Manager) //Manager - ok
                {
                    Menu.Menu3();
                    menuSelection = int.Parse(Console.ReadLine());
                    Console.Clear();
                    Console.WriteLine("\tBank Management System\n\n");

                    if (menuSelection == 1) //Calculate salaries - ok
                    {
                        Console.WriteLine($"Total salary: {unitOfWork.StaffService.TotalSalary()}");
                        Thread.Sleep(2000);
                    }
                    else if (menuSelection == 2) //Exit - ok
                    {
                        loginProgram = false;
                    }
                }
                else if (account.StaffType == StaffType.Worker) //Worker - ok
                {
                    Menu.Menu4();
                    menuSelection = int.Parse(Console.ReadLine());
                    Console.Clear();
                    Console.WriteLine("\tBank Management System\n\n");

                    if (menuSelection == 1) //Credit - ok
                    {
                        int r = 0;
                        Console.WriteLine("All clients >>>");
                        unitOfWork.ClientService.GetAll().ForEach(c =>
                        {
                            Console.Write($"{++r}. ");
                            Console.WriteLine(c.GetFullname());
                        });
                        Console.Write("Select: ");
                        int clientSelection = int.Parse(Console.ReadLine());

                        Console.Write("\nAmount: ");
                        double amount = double.Parse(Console.ReadLine());
                        Console.Write("Duration: ");
                        int durationMonth = int.Parse(Console.ReadLine());

                        Credit newCredit = new()
                        {
                            Client = unitOfWork.ClientService.GetByIndex(clientSelection - 1),
                            Amount = amount,
                            Percent = unitOfWork.BankService.GetPercent(),
                            Duration = durationMonth,
                            Payment = amount * unitOfWork.BankService.GetPercent() + amount / durationMonth
                        };

                        unitOfWork.CreditService.Add(newCredit);
                        Console.WriteLine("Added");
                        Thread.Sleep(1000);
                        Console.Clear();

                        //yekun neticeni print edir
                        Console.WriteLine(
                            $"Client: {newCredit.Client.GetFullname()}\n" +
                            $"Credit: {newCredit.Duration} months / {newCredit.Amount} manat\n" +
                            $"Total payment: {newCredit.Amount * newCredit.Percent + newCredit.Amount}\n" +
                            $"Payment per month: {(newCredit.Amount * newCredit.Percent + newCredit.Amount) / newCredit.Duration}\n" +
                            $"Percent: {Math.Round(newCredit.Percent * 100, 2)}%\n"
                            );
                        Console.WriteLine("To continue please press any key");
                        Console.ReadLine();
                    }
                    else if (menuSelection == 2) //Add new client - ok
                    {
                        Console.Write("Name: ");
                        string name = Console.ReadLine();
                        Console.Write("Surname: ");
                        string surname = Console.ReadLine();
                        Console.Write("Age: ");
                        int age = int.Parse(Console.ReadLine());
                        Console.Write("Live address: ");
                        string liveAddress = Console.ReadLine();
                        Console.Write("Work address: ");
                        string workAddress = Console.ReadLine();

                        Client newClient = new()
                        {
                            Name = name,
                            Surname = surname,
                            Age = age,
                            LiveAddress = liveAddress,
                            WorkAddress = workAddress
                        };

                        unitOfWork.ClientService.Add(newClient);
                        Console.WriteLine("New client added");
                        Thread.Sleep(1000);
                    }
                    else if (menuSelection == 3) //exit - ok
                    {
                        loginProgram = false;
                    }
                }
            }
        }
        else // account tapilmasa - ok
        {
            Console.WriteLine("Username or password is incorrect");
            Thread.Sleep(1000);
        }
    }
    else if (menuSelection == 2) // sign in - ok
    {
        Console.Write("Username: ");
        string username = Console.ReadLine();
        Console.Write("Password: ");
        string password = Console.ReadLine();
        Console.Write("Staff type (1-Ceo, 2-Manager, 3-Worker): ");
        int staffType = int.Parse(Console.ReadLine());

        Account newAccount = new()
        {
            Username = username,
            Password = password,
            StaffType = (StaffType)staffType
        };

        unitOfWork.AccountService.Add(newAccount);
        Console.WriteLine("\nAdded\n");
        Thread.Sleep(1000);
    }
    else if (menuSelection == 3) // exit - ok
    {
        program = false;
        Console.WriteLine("Exiting the program...");
        Thread.Sleep(1000);
    }

    Console.Clear();
}
