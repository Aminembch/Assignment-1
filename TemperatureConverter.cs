using System;
class Program
{
    static void Main()
    {
        Console.Write("Choose C or F: ");
        string choice = Console.ReadLine() ?? "";

        if (choice == "C")
        {
            Console.Write("Enter Celsius: ");
            double celsius = Convert.ToDouble(Console.ReadLine());

            double fahrenheit = (celsius * 1.8) + 32;
            Console.WriteLine(fahrenheit + " °F");
        }
        else if (choice == "F")
        {
            Console.Write("Enter Fahrenheit: ");
            double fahrenheit = Convert.ToDouble(Console.ReadLine());

            double celsius = (fahrenheit - 32) / 1.8;
            Console.WriteLine(celsius + " °C");
        }
        else
        {
            Console.WriteLine("😑 you dumb enter C or F !!");
        }
    }
}