// Exercise 11.1 (solution): parsing with missing values
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

string?[] raw = ["12", "abc", null, "30", "", "18"];
int?[] values = new int?[raw.Length];
for (int i = 0; i < raw.Length; i++)
{
    values[i] = ParseOrNull(raw[i]);
}

Console.WriteLine($"values: {string.Join(", ", Show(values))}");
Console.WriteLine($"Sum = {Sum(values)}, missing = {CountMissing(values)}, Average = {Format(Average(values))}");
Console.WriteLine($"Average of only missing values = {Format(Average([null, null]))}");

static int? ParseOrNull(string? text) => int.TryParse(text, out int number) ? number : null;

static int Sum(int?[] items)
{
    int sum = 0;
    foreach (int? item in items)
    {
        sum += item ?? 0;                           // missing values count as nothing
    }
    return sum;
}

static int CountMissing(int?[] items)
{
    int count = 0;
    foreach (int? item in items)
    {
        if (!item.HasValue)
        {
            count++;
        }
    }
    return count;
}

static double? Average(int?[] items)
{
    int count = items.Length - CountMissing(items);
    return count == 0 ? null : (double)Sum(items) / count;
}

static string[] Show(int?[] items)
{
    string[] result = new string[items.Length];
    for (int i = 0; i < items.Length; i++)
    {
        result[i] = items[i]?.ToString() ?? "null";
    }
    return result;
}

static string Format(double? value) => value?.ToString("F2") ?? "null";
