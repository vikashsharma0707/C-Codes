


using System;

class Program
{
    static void Main()
    {

        Console.WriteLine("Enter your name");
        string name = Console.ReadLine();

        Console.WriteLine("name " + name);


        Console.WriteLine("Enter first number");
        int a= Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Enter second number");
        int b= Convert.ToInt32(Console.ReadLine());

        int sum = a+b;

        Console.WriteLine("sum of two numbers is " + sum);
    }
}