// Listing 10.8: sorting edge cases: NaN, null, duplicates and stability
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

double[] measures = [3.5, double.NaN, -1, double.PositiveInfinity, 0.0, double.NegativeInfinity];
Array.Sort(measures);
Console.WriteLine($"doubles: {string.Join(", ", measures)}");

string?[] labels = ["delta", null, "alpha", "", "Charlie"];
Array.Sort(labels, StringComparer.Ordinal);
Console.WriteLine($"strings: {string.Join(", ", Quote(labels))}");

int[] fives = [5, 5, 5, 5, 5];
int[] steps = [1, 2, 2, 2, 2, 2, 3];
Console.WriteLine($"BinarySearch(fives, 5) = {Array.BinarySearch(fives, 5)}, BinarySearch(steps, 2) = {Array.BinarySearch(steps, 2)}");
Console.WriteLine($"FirstIndex(steps, 2) = {FirstIndex(steps, 2)}");

// 20 people in alphabetical order, with only three different ages
string[] names = new string[20];
int[] ages = new int[20];
for (int i = 0; i < names.Length; i++)
{
    names[i] = $"P{i:D2}";
    ages[i] = 20 + i % 3 * 10;                      // 20, 30, 40, 20, 30, 40, ...
}

string[] unstableNames = [.. names];
int[] unstableAges = [.. ages];
Array.Sort(unstableAges, unstableNames);
Console.WriteLine($"age 30, Array.Sort: {Thirty(unstableAges, unstableNames)}");

long[] keys = new long[ages.Length];
string[] stableNames = [.. names];
for (int i = 0; i < keys.Length; i++)
{
    keys[i] = (long)ages[i] * 1000 + i;             // the age first, then the original position
}
Array.Sort(keys, stableNames);
int[] stableAges = new int[keys.Length];
for (int i = 0; i < keys.Length; i++)
{
    stableAges[i] = (int)(keys[i] / 1000);
}
Console.WriteLine($"age 30, stable key: {Thirty(stableAges, stableNames)}");

static int FirstIndex(int[] sorted, int value)
{
    int index = Array.BinarySearch(sorted, value);
    if (index < 0)
    {
        return -1;
    }
    while (index > 0 && sorted[index - 1] == value)
    {
        index--;                                    // walk left to the first equal element
    }
    return index;
}

static string Thirty(int[] ages, string[] names)
{
    string result = "";
    for (int i = 0; i < names.Length; i++)
    {
        if (ages[i] == 30)
        {
            result += names[i] + " ";
        }
    }
    return result;
}

static string[] Quote(string?[] items)
{
    string[] result = new string[items.Length];
    for (int i = 0; i < items.Length; i++)
    {
        result[i] = items[i] is null ? "null" : $"\"{items[i]}\"";
    }
    return result;
}
