using System;

namespace Bai05;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter day: ");
        ReadInput("Please enter an integer between 1 and 31: ", t => t is >= 1 and <= 31, out var d);
        
        Console.Write("Enter month: ");
        ReadInput("Please enter an integer between 1 and 12: ", t => t is >= 1 and <= 12, out var m);
        
        Console.Write("Enter year: ");
        ReadInput("Please enter an integer greater or equal 1: ", t => t >= 1, out var y);

        if (DateTime.TryParse($"{m}/{d}/{y}", out _))
            Console.WriteLine($"{d}/{m}/{y} is {GetDayOfWeek(d, m, y)}");
        else
            Console.WriteLine("Input date is invalid");
    }

    static void ReadInput(string errorString, Func<int, bool> lambda, out int number)
    {
        while (true)
        {
            if (int.TryParse(Console.ReadLine(), out number))
            {
                if (lambda(number)) return;
            }

            Console.Write(errorString);
        }
    }

    static string GetDayOfWeek(int d, int m, int y)
    {
        switch (DayOfWeek(d, m, y))
        {
            case 0: return "Sunday";
            case 1: return "Monday";
            case 2: return "Tuesday";
            case 3: return "Wednesday";
            case 4: return "Thursday";
            case 5: return "Friday";
            case 6: return "Saturday";
            default: return "Error";
        }
    }
    
    static int DayOfWeek(int d, int m, int y)
    {
        int[] t = [0, 3, 2, 5, 0, 3, 5, 1, 4, 6, 2, 4];
        y -= (m < 3) ? 1 : 0;
        
        return (y + y/4 - y/100 + y/400 + t[m-1] + d) % 7;
    }
}