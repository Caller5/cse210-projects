using System;
using System.Collections.Concurrent;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("What is your magic number?");
        int guess = 0;
         Random randomGenerator = new Random();
        int magicnumber = randomGenerator.Next(1, 11);

    while (guess != magicnumber)
        {
            Console.Write("What is your guess?");
             guess = int.Parse(Console.ReadLine());
    if (magicnumber > guess)
    Console.Write("Higher!:" );
    else if (magicnumber < guess)
    Console.Write("Lower!:");
    else
    Console.Write("Correct");}
    }
}