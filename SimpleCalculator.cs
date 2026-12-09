using System;
class Program
{
    static void Main()
    {
        Console.Write("Enter the first number: ");
        double num1 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter the second number: ");
        double num2 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter an operation (+, -, *, /): ");
        string operation = Console.ReadLine() ?? "";

        if (operation == "+")
        {
            Console.WriteLine("Result: " + (num1 + num2));
        }
        else if (operation == "-")
        {
            Console.WriteLine("Result: " + (num1 - num2));
        }
        else if (operation == "*")
        {
            Console.WriteLine("Result: " + (num1 * num2));
        }
        else if (operation == "/")
        {
            if (num2 != 0)
            {
                Console.WriteLine("Result: " + (num1 / num2));
            }
            else
            {
                Console.WriteLine("Cannot divide by zero.");
            }
        }
        else
        {
            Console.WriteLine("Invalid operation.");
        }
    }
}