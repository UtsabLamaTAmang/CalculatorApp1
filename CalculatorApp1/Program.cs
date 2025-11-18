using System;

class Program
{
    static void Main(string[] args)
    {
        Calculator calc = new Calculator();

        // Call PrintWelcome()
        calc.PrintWelcome();

        // Call Add()
        int sum = calc.Add(10, 20);
        Console.WriteLine("Addition: " + sum);

        // Call Multiply() with two parameters
        int mul1 = calc.Multiply(5, 4);
        Console.WriteLine("Multiplication (two numbers): " + mul1);

        // Call Multiply() with only one parameter (uses default value 1)
        int mul2 = calc.Multiply(7);
        Console.WriteLine("Multiplication (default parameter): " + mul2);
    }
}
