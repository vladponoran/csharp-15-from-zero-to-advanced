// Listing 6.12: searching inside strings
string text = "The quick brown fox jumps over the lazy dog";

Console.WriteLine($"Contains(\"fox\"): {text.Contains("fox")}");
Console.WriteLine($"Contains(\"Fox\"): {text.Contains("Fox")}");
Console.WriteLine($"Contains(\"Fox\", OrdinalIgnoreCase): {text.Contains("Fox", StringComparison.OrdinalIgnoreCase)}");
Console.WriteLine($"StartsWith(\"The\"): {text.StartsWith("The")}, EndsWith('g'): {text.EndsWith('g')}");

Console.WriteLine($"IndexOf('o'): {text.IndexOf('o')}, LastIndexOf('o'): {text.LastIndexOf('o')}");
Console.WriteLine($"IndexOf('o', 13): {text.IndexOf('o', 13)}");
Console.WriteLine($"IndexOf(\"cat\"): {text.IndexOf("cat")}");
Console.WriteLine($"IndexOfAny(['x', 'z']): {text.IndexOfAny(['x', 'z'])}");

int count = 0;
int position = text.IndexOf("the", StringComparison.OrdinalIgnoreCase);
while (position >= 0)
{
    count++;
    position = text.IndexOf("the", position + 1, StringComparison.OrdinalIgnoreCase);
}
Console.WriteLine($"\"the\" appears {count} times, ignoring case");

int letterO = 0;
foreach (char c in text)
{
    if (c == 'o')
    {
        letterO++;
    }
}
Console.WriteLine($"Count of 'o' with foreach: {letterO}");
