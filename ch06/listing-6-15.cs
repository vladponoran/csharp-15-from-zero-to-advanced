// Listing 6.15: edge cases of the everyday methods
static string Show(string[] parts) => $"{parts.Length} [{string.Join("|", parts)}]";

Console.WriteLine($"\"\".Split(','):            {Show("".Split(','))}");
Console.WriteLine($"\"\".Split(',', Remove...):  {Show("".Split(',', StringSplitOptions.RemoveEmptyEntries))}");
Console.WriteLine($"\",\".Split(','):           {Show(",".Split(','))}");
Console.WriteLine($"Split() on white space:   {Show(" a\tb \n c ".Split())}");
Console.WriteLine($"Split(null, Remove...):   {Show(" a\tb \n c ".Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))}");
Console.WriteLine($"Split(\"\"):                {Show("abc".Split(""))}");

Console.WriteLine($"IndexOf(\"\"): {"abc".IndexOf("", StringComparison.Ordinal)}, Contains(\"\"): {"abc".Contains("")}, StartsWith(\"\"): {"abc".StartsWith("", StringComparison.Ordinal)}");
Console.WriteLine($"Replace(\"b\", null): {"abcabc".Replace("b", null)}");
try
{
    "abc".Replace("", "x");
}
catch (ArgumentException e)
{
    Console.WriteLine($"Replace(\"\", ...): {e.GetType().Name}: {e.Message}");
}

Console.WriteLine($"Join with null and empty: [{string.Join(",", ["a", null, "", "b"])}]");
Console.WriteLine($"Concat with null: [{string.Concat("a", null, "b")}], null + null: [{(string?)null + null}]");

string nbsp = "\u00A0 text\u00A0";
string zeroWidth = "\u200Btext\u200B";
Console.WriteLine($"NBSP is white space: {char.IsWhiteSpace('\u00A0')}, trimmed length: {nbsp.Trim().Length}");
Console.WriteLine($"zero-width space is white space: {char.IsWhiteSpace('\u200B')}, trimmed length: {zeroWidth.Trim().Length}");
Console.WriteLine($"Trim(\"ab\"): [{"abxba".Trim("ab".ToCharArray())}], Substring(3, 0): [{"abc".Substring(3, 0)}]");
