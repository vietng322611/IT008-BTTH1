using System;

namespace Bai03;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter day: ");
        ReadInput(out var d);
        
        Console.Write("Enter month: ");
        ReadInput(out var m);
        
        Console.Write("Enter year: ");
        ReadInput(out var y);
        
        if (DateTime.TryParse($"{m}/{d}/{y}", out _))
        {
            Console.WriteLine("Input date is valid");
            return;
        }

        Console.WriteLine("Input date is invalid");
    }
    
    static void ReadInput(out int number)
    {
        while (true)
        {
            if (int.TryParse(Console.ReadLine(), out number))
                return;
            
            Console.Write("Please enter an integer: ");
        }
    }
}