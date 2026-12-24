// Exercise 6.4 (solution): counting words
using System.Text;

string line = "  the quick   brown\tfox jumps over the lazy dog ";
string[] words = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);

string longest = "";
StringBuilder capitalized = new();
foreach (string word in words)
{
    if (word.Length > longest.Length)
    {
        longest = word;
    }
    if (capitalized.Length > 0)
    {
        capitalized.Append(' ');
    }
    capitalized.Append(char.ToUpperInvariant(word[0])).Append(word, 1, word.Length - 1);
}

Console.WriteLine($"Words: {words.Length}");
Console.WriteLine($"Longest: {longest}");
Console.WriteLine($"Capitalized: {capitalized}");
