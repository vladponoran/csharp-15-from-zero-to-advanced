// Listing 44.36: a pattern or a method of string?
using System.Globalization;
using System.Text.RegularExpressions;

string line = "978-0441013593; Dune ;412 pages";

// The same answers, and the second one says more clearly what is meant
Console.WriteLine($"{Regex.IsMatch(line, "Dune")} {line.Contains("Dune")}");
Console.WriteLine($"{Regex.IsMatch(line, "^978")} {line.StartsWith("978", StringComparison.Ordinal)}");
Console.WriteLine($"[{Regex.Replace("  Dune  ", @"^\s+|\s+$", "")}] [{"  Dune  ".Trim()}]");
Console.WriteLine($"[{Regex.Replace(line, @"\s*;\s*", "|")}] [{string.Join('|', line.Split(';', StringSplitOptions.TrimEntries))}]");
Console.WriteLine($"{Regex.IsMatch("12a4", "^[0-9]+$")} {"12a4".All(char.IsAsciiDigit)}");

// A number at the beginning of a text, new in .NET 11
if (int.TryParsePartial("412 pages", NumberStyles.None, CultureInfo.InvariantCulture, out int pages, out int used))
{
    Console.WriteLine($"{pages}, and the rest is '{"412 pages"[used..]}'");
}
Match m = Regex.Match("412 pages", @"^\d+");
Console.WriteLine($"{int.Parse(m.Value, CultureInfo.InvariantCulture)}, and the rest is '{"412 pages"[m.Length..]}'");
