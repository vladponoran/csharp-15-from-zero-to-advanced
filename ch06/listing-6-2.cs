// Listing 6.2: length, characters, null and empty strings
string word = "Bucharest";
Console.WriteLine($"Length: {word.Length}");
Console.WriteLine($"First: {word[0]}, last: {word[word.Length - 1]}, last with ^1: {word[^1]}");
Console.WriteLine($"Characters 0 to 2: {word[..3]}, Substring(3, 4): {word.Substring(3, 4)}");

try
{
    char beyond = word[word.Length];
}
catch (IndexOutOfRangeException e)
{
    Console.WriteLine($"word[Length]: {e.Message}");
}

string line = new string('-', 20);
Console.WriteLine(line);

string? nothing = null;
string empty = "";
string spaces = "   ";
Console.WriteLine($"empty == string.Empty: {empty == string.Empty}");
Console.WriteLine($"IsNullOrEmpty:      {string.IsNullOrEmpty(nothing)}, {string.IsNullOrEmpty(empty)}, {string.IsNullOrEmpty(spaces)}");
Console.WriteLine($"IsNullOrWhiteSpace: {string.IsNullOrWhiteSpace(nothing)}, {string.IsNullOrWhiteSpace(empty)}, {string.IsNullOrWhiteSpace(spaces)}");
Console.WriteLine($"Length of null with ?.: {nothing?.Length.ToString() ?? "(null)"}");
