//make program sum even numbers from 1 to 100
using System;
class Program
{
    static void Main(string[] args)
    {
        int sum = 0;
        for (int i = 1; i <= 100; i++)
        {
            if (i % 2 == 0)
            {
                sum += i;
            }
        }
        Console.WriteLine("The sum of even numbers from 1 to 100 is: " + sum);
    }
}