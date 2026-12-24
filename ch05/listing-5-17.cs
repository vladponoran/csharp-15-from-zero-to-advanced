// Listing 5.17: Parse, TryParse and Convert
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

int a = int.Parse("42");
double d = double.Parse("3.75");
bool flag = bool.Parse("True");
Console.WriteLine($"Parse: {a + 1}, {d * 2}, {!flag}");

try
{
    int bad = int.Parse("forty-two");
}
catch (FormatException e)
{
    Console.WriteLine($"int.Parse(\"forty-two\"): {e.Message}");
}

string[] inputs = ["17", " 8 ", "3.5", "abc", "99999999999", ""];
foreach (string input in inputs)
{
    if (int.TryParse(input, out int value))
    {
        Console.WriteLine($"\"{input}\" -> {value}");
    }
    else
    {
        Console.WriteLine($"\"{input}\" is not an int");
    }
}

Console.WriteLine($"Convert.ToInt32(\"123\") = {Convert.ToInt32("123")}");
Console.WriteLine($"Convert.ToInt32(2.5) = {Convert.ToInt32(2.5)}, Convert.ToInt32(3.5) = {Convert.ToInt32(3.5)}");
Console.WriteLine($"Convert.ToInt32((string?)null) = {Convert.ToInt32((string?)null)}");
Console.WriteLine($"Convert.ToBoolean(1) = {Convert.ToBoolean(1)}");
Console.WriteLine($"Convert.ToString(255, 2) = {Convert.ToString(255, 2)}, Convert.ToInt32(\"ff\", 16) = {Convert.ToInt32("ff", 16)}");
Console.WriteLine($"42.ToString() + \"!\" = {42.ToString() + "!"}");
