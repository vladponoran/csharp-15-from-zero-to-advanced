// Listing 5.11: increment on other types, and the left side evaluated once
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

char letter = 'a';
letter++;
letter += (char)2;
Console.WriteLine($"letter = {letter}");

double temperature = 20.5;
temperature++;
Console.WriteLine($"temperature = {temperature}");

int[] counts = [10, 20, 30];
int index = 0;
counts[index++] += 5;
Console.WriteLine($"counts = [{string.Join(", ", counts)}], index = {index}");

counts[Pick()] *= 2;
Console.WriteLine($"counts = [{string.Join(", ", counts)}]");

int i = 5;
i = i++;
Console.WriteLine($"after i = i++: {i}");

int Pick()
{
    Console.WriteLine("  Pick() called");
    return 2;
}
