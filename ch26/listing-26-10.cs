// Listing 26.10: walking through a dictionary
var years = new Dictionary<string, int>
{
    ["Dune"] = 1965, ["Emma"] = 1815, ["Walden"] = 1854, ["Ulysses"] = 1922, ["Beloved"] = 1987,
};

foreach (KeyValuePair<string, int> pair in years)    // each element is a key-value pair
{
    Console.Write($"{pair.Key}={pair.Value} ");
}
Console.WriteLine();

foreach (var (title, year) in years)                 // deconstruction (section 20.3)
{
    Console.Write($"{title}:{year} ");
}
Console.WriteLine();

Console.WriteLine($"Keys:   {string.Join(", ", years.Keys)}");
Console.WriteLine($"Values: {string.Join(", ", years.Values)}");

years.Remove("Emma");
years.Remove("Ulysses");
years["Middlemarch"] = 1871;
years["Persuasion"] = 1817;
Console.WriteLine($"after removing and adding: {string.Join(", ", years.Keys)}");

foreach (var (title, year) in years)
{
    if (year < 1860)
    {
        years.Remove(title);                         // allowed: Remove does not invalidate the loop
    }
    else
    {
        years[title] = year + 1;                     // allowed: replacing the value of an existing key
    }
}
Console.WriteLine($"after the loop:            {string.Join(", ", years)}");

try
{
    foreach (string title in years.Keys)
    {
        years["Walden"] = 1854;                      // a new key: the loop fails
    }
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"adding during the loop:    {e.Message}");
}
