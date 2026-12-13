using System;

class Program
{
    static void Main()
    {
        Console.Write("How many grades? ");
        int n = Convert.ToInt32(Console.ReadLine());

        double total = 0;

        for (int i = 0; i < n; i++)
        {
            Console.Write("Enter your grade: ");
            double grade = Convert.ToDouble(Console.ReadLine());
            total += grade;
        }

        double average = total / n;

        Console.WriteLine("Average: " + average.ToString("F2"));

        if (average >= 3)
        {
            Console.WriteLine("The student passed.");
        }
        else
        {
            Console.WriteLine("The student failed.");
        }
    }
}