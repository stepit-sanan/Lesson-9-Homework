namespace Lesson_9___Homework.Common;

internal static class Menu
{
    public static void Menu1()
    {
        Console.WriteLine(
            "1. Log In\n" +
            "2. Sign In\n" +
            "3. Exit"
            );
        Console.Write("Select: ");
    }

    public static void Menu2() //ceo
    {
        Console.WriteLine(
            "1. Change percent\n" +
            "2. Hire an employee\n" +
            "3. Exit"
            );
        Console.Write("Select: ");
    }

    public static void Menu3() //Manager
    {
        Console.WriteLine(
            "1. Calculate salaries\n" +
            "2. Exit"
            );
        Console.Write("Select: ");
    }

    public static void Menu4() //Worker
    {
        Console.WriteLine(
            $"1. Credit\n" +
            $"2. Add new client\n" +
            $"3. Exit"
            );
    }
}
