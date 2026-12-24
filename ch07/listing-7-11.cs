// Listing 7.11: definite assignment and the scope of pattern variables
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

object?[] values = [42, "hello", 3.5, null];

foreach (object? value in values)
{
    string description;
    if (value is int number)
    {
        description = $"an int, twice it is {number * 2}";
    }
    else if (value is string text && text.Length > 3)
    {
        description = $"a string of {text.Length} characters";
    }
    else if (value is null)
    {
        description = "null";
    }
    else
    {
        description = $"something else: {value}";
    }
    Console.WriteLine(description);
}

Console.WriteLine(Half("10"));
Console.WriteLine(Half("ten"));

static string Half(string input)
{
    if (!int.TryParse(input, out int parsed))
    {
        return $"'{input}' is not a number";
    }
    // parsed is still in scope here, and definitely assigned.
    return $"half of {parsed} is {parsed / 2}";
}
