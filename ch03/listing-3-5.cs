// Listing 3.5: the same kind of program with an explicit Main method
using System;

namespace Anatomy;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Hello from Main!");
        Console.WriteLine($"Arguments: {args.Length}");
    }
}
