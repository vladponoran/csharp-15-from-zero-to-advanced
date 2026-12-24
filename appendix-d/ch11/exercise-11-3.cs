// Exercise 11.3 (solution): initials of a name that may be missing
string?[] names = ["Ada Lovelace", "  grace   brewster  hopper ", "Linus", "", "   ", null];
foreach (string? name in names)
{
    string shown = name is null ? "null" : $"\"{name}\"";
    Console.WriteLine($"{shown,-30} -> {Initials(name) ?? "(no initials)"}");
}

static string? Initials(string? fullName)
{
    if (string.IsNullOrWhiteSpace(fullName))
    {
        return null;                                // nothing to work with
    }
    string[] parts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    string result = "";
    foreach (string part in parts)
    {
        result += char.ToUpperInvariant(part[0]) + ".";
    }
    return result;
}
