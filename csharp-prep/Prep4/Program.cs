using System;
using System.Globalization;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<int> numbers = new List<int>();
        List<string> words = new List<string>();
    int number = -1;
    while  (number != 0)
    {
        Console.WriteLine("Enter a list on numbers, type 0 when finished");
        }

        string response = Console.ReadLine();
        number = int.Parse(response);
        if (number!=0 )
        {numbers.Add(number);
        }
        int sum = 0;
        foreach (int numberss in numbers)
        {
            sum+=numberss;
        }
        Console.WriteLine($"The sum is:{sum}");
        if (number >1)
        (average = float)(sum) / numbers.count);
        Console.WriteLine($"The average is:{average}");

    }
}