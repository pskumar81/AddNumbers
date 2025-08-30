using System;
using System.Collections.Generic;

class NumberAdder
{
    private readonly List<int> _numbers;

    public NumberAdder(IEnumerable<int> numbers)
    {
        _numbers = new List<int>(numbers);
    }

    public int Add()
    {
        int sum = 0;
        foreach (var num in _numbers)
        {
            sum += num;
        }
        return sum;
    }
}

class Program
{
    static void Main()
    {
        Console.Write("Enter the first number: ");
        int num1 = int.Parse(Console.ReadLine() ?? "0");

        Console.Write("Enter the second number: ");
        int num2 = int.Parse(Console.ReadLine() ?? "0");

        var adder = new NumberAdder(new[] { num1, num2 });
        int result = adder.Add();

        Console.WriteLine($"The sum is: {result}");

        Console.ReadLine();
    }
}