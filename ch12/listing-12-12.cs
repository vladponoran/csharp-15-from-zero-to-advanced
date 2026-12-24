// Listing 12.12: throw helpers: methods that always throw, and [DoesNotReturn]
using System.Diagnostics.CodeAnalysis;

Console.WriteLine(Describe("Ana", 34));
string?[] names = [null, "Bogdan"];
int[] ages = [20, -3];
for (int i = 0; i < names.Length; i++)
{
    try
    {
        Console.WriteLine(Describe(names[i], ages[i]));
    }
    catch (ArgumentException e)
    {
        Console.WriteLine($"{e.ParamName}: {e.Message}");
    }
}

static string Describe(string? name, int age)
{
    if (string.IsNullOrEmpty(name))
    {
        ThrowInvalid(nameof(name), "A name is required.");
    }
    if (age < 0)
    {
        ThrowInvalid(nameof(age), $"The age cannot be negative, but it was {age}.");
    }
    return $"{name.ToUpper()} is {age}";            // no warning: the compiler knows name is not null here
}

[DoesNotReturn]                                     // tells the null analysis that this method never returns
static void ThrowInvalid(string parameter, string message)
{
    throw new ArgumentException(message, parameter);
}
