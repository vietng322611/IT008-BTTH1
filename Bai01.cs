using System;

namespace Bai01;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter number of elements: ");
        int n;
        while (true)
        {
            if (int.TryParse(Console.ReadLine(), out n))
                if (n > 0) break;
            Console.Write("Please enter an integer greater than 0: ");
        }
        
        Console.Clear();

        GenerateArray(n, out var a);

        while (true)
        {
            var choice = AskChoice();
            switch (choice)
            {
                case 1:
                    PrintArray(a);
                    break;
                case 2:
                    Console.WriteLine("Sum of odd numbers: " + OddSum(a));
                    break;
                case 3:
                    Console.WriteLine("Count of prime numbers: " + CountPrime(a));
                    break;
                case 4:
                    Console.WriteLine("Smallest square number: " + MinSquareNumber(a));
                    break;
                default:
                    return;
            }

            Console.Write("Press any key to continue...");
            Console.ReadKey();
            Console.Clear();
        }
    }

    static int AskChoice()
    {
        int choice;
        Console.WriteLine("1. Print array");
        Console.WriteLine("2. Calculate sum of odd numbers in the array");
        Console.WriteLine("3. Count prime numbers in the array");
        Console.WriteLine("4. Find the smallest square number in the array");
        Console.WriteLine("0. Quit");
        Console.Write("Enter your choice: ");
        while (true)
        {
            if (int.TryParse(Console.ReadLine(), out choice)) break;
            Console.Write("Please enter an integer from 0 to 4: ");
        }

        return choice;
    }

    static void GenerateArray(int n, out int[] a)
    {
        a = new int[n];
        for (int i = 0; i < n; i++)
            a[i] = new Random().Next(-1000, 1000);
    }

    static void PrintArray(int[] a)
    {
        foreach (var t in a)
            Console.Write(t + " ");
        Console.WriteLine();
    }

    static int OddSum(int[] a)
    {
        var sum = 0;
        foreach (var t in a)
        {
            if (t % 2 == 1)
                sum += t;
        }

        return sum;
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

    static int CountPrime(int[] a)
    {
        var count = 0;
        foreach (var t in a)
        {
            if (IsPrime(t))
                count++;
        }

        return count;
    }

    static int MinSquareNumber(int[] a)
    {
        var minVal = -1;
        foreach (var t in a)
        {
            if (t < 0) continue;
            var tmp = Math.Sqrt(t);
            if ((int)Math.Floor(tmp) != (int)Math.Ceiling(tmp)) continue;
            if (minVal == -1 || minVal > tmp)
                minVal = t;
        }
        return minVal;
    }
}