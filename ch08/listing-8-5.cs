// Listing 8.5: loops that do not end the way you expect
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

int guard = 0;
for (byte b = 250; b <= 255; b++)
{
    Console.Write($"{b} ");
    if (++guard == 8)
    {
        Console.WriteLine("... a byte is always <= 255: stopped by a guard");
        break;
    }
}

guard = 0;
for (uint u = 2; u >= 0; u--)
{
    Console.Write($"{u} ");
    if (++guard == 5)
    {
        Console.WriteLine("... a uint is always >= 0: stopped by a guard");
        break;
    }
}

guard = 0;
for (int i = int.MaxValue - 2; i <= int.MaxValue; i++)
{
    Console.Write($"{i} ");
    if (++guard == 5)
    {
        Console.WriteLine("... an int is always <= int.MaxValue: stopped by a guard");
        break;
    }
}

try
{
    for (int i = int.MaxValue - 2; i <= int.MaxValue; i = checked(i + 1))
    {
        Console.Write($"{i} ");
    }
}
catch (OverflowException e)
{
    Console.WriteLine($"<- checked: {e.Message}");
}

int count = 0;
for (double x = 0; x != 1.0; x += 0.1)
{
    count++;
    if (count == 15)
    {
        Console.WriteLine($"x != 1.0 never became false: x = {x}");
        break;
    }
}

count = 0;
for (double x = 0; x < 1.0; x += 0.1)
{
    count++;
}
Console.WriteLine($"x < 1.0 with steps of 0.1: {count} iterations, not 10");

count = 0;
for (int i = 0; i < 10; i++)
{
    count++;
}
Console.WriteLine($"an integer counter: exactly {count} iterations");

int[] values = [1, 2, 3, 4, 5];
for (int i = 0; i < values.Length; i++)
{
    if (values[i] % 2 == 0)
    {
        i++;
    }
    Console.Write($"{values[i]} ");
}
Console.WriteLine("<- changing i inside the body skips elements");
