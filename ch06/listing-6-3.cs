// Listing 6.3: a string is a sequence of chars
string word = "Constantinople";

int vowels = 0;
foreach (char c in word)
{
    if ("aeiouAEIOU".Contains(c))
    {
        vowels++;
    }
}
Console.WriteLine($"{word} has {word.Length} chars and {vowels} vowels");

char[] letters = word.ToCharArray();
Array.Sort(letters);
Console.WriteLine($"sorted chars: {new string(letters)}");

Array.Reverse(letters);
Console.WriteLine($"reversed:     {new string(letters)}");

char[] part = word.ToCharArray(0, 5);
part[0] = 'K';
Console.WriteLine($"copy changed: {new string(part)}, original: {word}");

Console.WriteLine($"from chars 3..6 of an array: {new string(letters, 3, 4)}");
