// Listing 10.13: collection expressions and the spread element
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

int[] none = [];                                    // an empty array
int[] small = [1, 2, 3];
int[] large = [100, 200];
int[] combined = [0, .. small, 50, .. large];       // spread: insert all elements of an array
Console.WriteLine($"none: {none.Length} elements; combined: {string.Join(", ", combined)}");

int[] copy = [.. small];                            // the shortest way to copy an array
copy[0] = -1;
Console.WriteLine($"copy[0] = {copy[0]}, small[0] = {small[0]}");

char[] letters = [.. "abc", 'd'];                   // a string is a sequence of char
Console.WriteLine($"letters: {new string(letters)}");

long[] widened = [1, 2, int.MaxValue];              // each element converts to long
double[] fromInts = [.. small, 0.5];                 // spread elements convert too
Console.WriteLine($"widened[2] = {widened[2]}, fromInts = {string.Join(", ", fromInts)}");

int[][] jagged = [[1], [2, 3], []];                 // nested collection expressions
Console.WriteLine($"jagged rows: {jagged[0].Length}, {jagged[1].Length}, {jagged[2].Length}");

int[] middle = [.. small[1..], .. large[..1]];      // spread combined with ranges
Console.WriteLine($"middle: {string.Join(", ", middle)}");

PrintAll([4, 5, 6]);                                // a collection expression as an argument
PrintAll([]);
Console.WriteLine($"Total([.. small, .. large]) = {Total([.. small, .. large])}");

static void PrintAll(int[] items)
{
    Console.WriteLine($"PrintAll received {items.Length} item(s): {string.Join(" ", items)}");
}

static int Total(params int[] values)
{
    int sum = 0;
    foreach (int v in values)
    {
        sum += v;
    }
    return sum;
}
