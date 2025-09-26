using System;
using System.Linq;

namespace Bai04;

class Program
{
    static void Main(string[] args)
    {
        int[] month31 = [1, 3, 5, 7, 8, 10, 12];
        int[] month30 = [4, 6, 9, 11];

        Console.Write("Enter month: ");
        ReadInput("Please enter an integer between 1 and 12: ", t => t is >= 1 and <= 12, out var m);
        
        Console.Write("Enter year: ");
        ReadInput("Please enter an integer greater or equal 1: ", t => t >= 1, out var y);

        if (month31.Contains(m))
            Console.WriteLine("This month has 31 days");
        else if (month30.Contains(m))
            Console.WriteLine("This month has 30 days");
        else if (m == 2)
        {
            if ((y % 4 == 0 && y % 100 != 0) || (y % 400 == 0))
                Console.WriteLine("This month has 29 days");
            else
                Console.WriteLine("This month has 28 days");
        }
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
}