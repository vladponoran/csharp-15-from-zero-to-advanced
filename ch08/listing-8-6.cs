// Listing 8.6: foreach over arrays and strings
using System.Globalization;
using System.Text;
Console.OutputEncoding = Encoding.UTF8;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

string[] cities = ["Cluj", "Iași", "Timișoara"];
foreach (string city in cities)
{
    Console.Write($"{city} ");
}
Console.WriteLine();

int letters = 0;
foreach (char c in "C# 15 loops")
{
    if (char.IsLetter(c))
    {
        letters++;
    }
}
Console.WriteLine($"letters: {letters}");

double[] prices = [9.5, 12, 3.25];
double total = 0;
foreach (var price in prices)          // var: price is a double
{
    total += price;
}
Console.WriteLine($"total: {total}");

int[,] grid = { { 1, 2 }, { 3, 4 } };
foreach (int cell in grid)
{
    Console.Write($"{cell} ");
}
Console.WriteLine("<- a 2D array, row by row");

double[] measurements = [1.9, 2.5, 7.99];
foreach (int whole in measurements)    // explicit conversion double -> int
{
    Console.Write($"{whole} ");
}
Console.WriteLine("<- each double converted to int");

int[] scores = [1, 2, 3];
for (int i = 0; i < scores.Length; i++)
{
    scores[i] *= 10;                   // foreach could not do this: its variable is read-only
}
Console.WriteLine($"changed with for: {scores[0]}, {scores[1]}, {scores[2]}");
