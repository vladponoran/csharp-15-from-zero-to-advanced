// Exercise 9.3 (solution): overloads of Max
using System.Globalization;

internal class Program
{
    private static void Main()
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        Console.WriteLine(Max(3, 9));
        Console.WriteLine(Max(3, 9, 4));
        Console.WriteLine(Max(3, 9, 4, 12, 7));
        Console.WriteLine(Max(2.5, 1.5));
        Console.WriteLine(Max(3, 2.5));          // int converts to double: Max(double, double)
        try
        {
            Console.WriteLine(Max());
        }
        catch (ArgumentException e)
        {
            Console.WriteLine($"ArgumentException: {e.Message}");
        }
    }

    private static int Max(int a, int b)
    {
        Console.Write("Max(int, int): ");
        return a > b ? a : b;
    }

    private static int Max(int a, int b, int c)
    {
        Console.Write("Max(int, int, int): ");
        return Max(Max(a, b), c);
    }

    private static double Max(double a, double b)
    {
        Console.Write("Max(double, double): ");
        return a > b ? a : b;
    }

    private static int Max(params int[] values)
    {
        Console.Write($"Max(params int[]) with {values.Length} values: ");
        if (values.Length == 0)
        {
            throw new ArgumentException("At least one value is required.", nameof(values));
        }
        int result = values[0];
        foreach (int v in values)
        {
            if (v > result)
            {
                result = v;
            }
        }
        return result;
    }
}
