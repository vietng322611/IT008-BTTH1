using System;

namespace Bai02;

class Program
{
    static void Main(string[] args)
    {
        int n;
        Console.Write("Enter an integer: ");
        while (true)
        {
            if (int.TryParse(Console.ReadLine(), out n))
                break;
            Console.Write("Please enter an integer greater than 0: ");
        }
        var sum = 0;
        for (var i = 2; i < n; i++) {
            if (IsPrime(i))
                sum += i;
        }
        Console.WriteLine("Sum of prime numbers: " + sum);
    }

    static bool IsPrime(int n)
    {
        if (n < 2) return false;
        for (var i = 2; i <= Math.Sqrt(n); i++)
        {
            if (n % i == 0)
                return false;
        }

        return true;
    }
}