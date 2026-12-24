// Listing 11.2: where null values come from, and failing fast
Console.SetIn(new StringReader("first line"));     // input with a single line (Listing 8.2)
string? line1 = Console.ReadLine();
string? line2 = Console.ReadLine();                 // no more input: null
Console.WriteLine($"line1 = \"{line1}\", line2 is null: {line2 is null}");

string[] fruits = ["apple", "banana", "cherry"];
string? b = FindByPrefix(fruits, "b");
string? x = FindByPrefix(fruits, "x");
Console.WriteLine($"FindByPrefix b: {b}, FindByPrefix x is null: {x is null}");

// A null stored now fails much later, far from where it came from
string?[] labels = new string?[3];
labels[0] = FindByPrefix(fruits, "a");
labels[1] = FindByPrefix(fruits, "k");              // the real mistake: no fruit starts with k
labels[2] = FindByPrefix(fruits, "c");
try
{
    for (int i = 0; i < labels.Length; i++)
    {
        Console.WriteLine($"label {i}: {labels[i]!.ToUpper()}");   // ! as in Listing 11.1
    }
}
catch (NullReferenceException)
{
    Console.WriteLine("NullReferenceException while printing, not where the null was stored");
}

// Failing fast: check the argument at the start of the method
Console.WriteLine($"CountVowels(\"education\") = {CountVowels("education")}");
try
{
    CountVowels(x!);
}
catch (ArgumentNullException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
}
try
{
    ArgumentException.ThrowIfNullOrWhiteSpace("   ");
}
catch (ArgumentException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
}

static string? FindByPrefix(string[] words, string prefix)
{
    foreach (string word in words)
    {
        if (word.StartsWith(prefix, StringComparison.Ordinal))
        {
            return word;
        }
    }
    return null;                                    // "not found" is expressed as null
}

static int CountVowels(string text)
{
    ArgumentNullException.ThrowIfNull(text);        // a clear error, at once, with the parameter name
    int count = 0;
    foreach (char c in text)
    {
        if ("aeiou".Contains(c))
        {
            count++;
        }
    }
    return count;
}
