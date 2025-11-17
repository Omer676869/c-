using System;
using System.Net.Sockets;

class Program
{

    static void Main()
    {
        Task4();
    }
    static void Task1()
    {
        Console.Write("Enter a number: ");
        int i = int.Parse(Console.ReadLine());

        if (i < 0)
        {
            Console.WriteLine("Negative Number");
        }
        else if (i == 0)
        {
            Console.WriteLine("Number is Zero");
        }
        else
        {
            Console.WriteLine(i % 2 == 0 ? "Even" : "Odd");
        }
    }
    static void Task2()
    {
        Console.WriteLine("Business or Private?"); string type = Console.ReadLine().ToLower();
        Console.Write("What is your Usage?: "); double usage = double.Parse(Console.ReadLine());
        double add = 0;

        if (type == "business")
        {
            add = 0.15;
        }
        else if (type == "private")
        {
            add = 0.05;
        }

        if (usage < 300)
        {
            Console.WriteLine("You have to Pay: " + (usage * 0.5 * add));
        }
        else if (usage >= 300 && usage < 600)
        {
            Console.WriteLine("You have to Pay: " + (usage * 0.7 * add));
        }
        else if (usage >= 600)
        {
            Console.WriteLine("You have to Pay: " + (usage * 1 * add));
        }
    }

    static void Task3()
    {
        Console.WriteLine("City Drive? (true/false): ");
        bool isCity = bool.Parse(Console.ReadLine());

        int ticket;
        if (isCity)
        {
            ticket = 6;
        }
        else
        {
            ticket = 12;
        }

        Console.WriteLine("What are you: a Student, a Pensioner, or Normal?: ");
        string passengerType = Console.ReadLine().ToLower();

        double discount = 0;
        if (passengerType == "student")
        {
            discount = 0.20;
        }
        else if (passengerType == "pensioner")
        {
            discount = 0.30;
        }
        double finalPrice = ticket * (1 - discount);
        Console.WriteLine("Final price: " + finalPrice);

    }

    static void Task4()
    {
        Console.WriteLine("Select a Room:\n1. Normal Room ($400)\n2. Upgraded Room ($700)");
        int choice = int.Parse(Console.ReadLine());

        double price = 0;
        if (choice == 1) { price = 400; }
        else if (choice == 2) { price = 700; }

        Console.WriteLine("Weekend? (true/false):");
        bool isWeekend = bool.Parse(Console.ReadLine());

        if (isWeekend) price *= 1.3;

        Console.WriteLine("Final Price: $" + price);
    }
}
