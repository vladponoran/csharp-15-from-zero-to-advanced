// Exercise 6.1 (solution): initials
string fullName = "  ada   king  lovelace ";

string[] parts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
string initials = "";
foreach (string part in parts)
{
    initials += char.ToUpperInvariant(part[0]) + ".";
}

Console.WriteLine($"[{fullName}] -> {initials}");
