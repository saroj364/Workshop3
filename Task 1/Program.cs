// See https://aka.ms/new-console-template for more information
// See https://aka.ms/new-console-template for more information
using System;

class Program
{
    static void Main(string[] args)
    {
        Operator op = new Operator();

        op.Add(20, 5);
        op.Subtract(23, 5);
        op.Multiply(20, 5);
        op.Divide(33, 5);

        op.OddEvenFinder(7);
        op.OddEvenFinder(12);

        Console.ReadLine();
    }


}





