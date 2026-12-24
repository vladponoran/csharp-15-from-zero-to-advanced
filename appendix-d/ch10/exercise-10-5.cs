// Exercise 10.5 (solution): letter frequencies
string text = "The quick brown fox jumps over the lazy dog, then naps.";
int[] counts = new int[26];                         // counts[0] for 'a', ..., counts[25] for 'z'
foreach (char ch in text.ToLowerInvariant())
{
    if (ch >= 'a' && ch <= 'z')
    {
        counts[ch - 'a']++;
    }
}

int most = 0;
for (int i = 1; i < counts.Length; i++)
{
    if (counts[i] > counts[most])
    {
        most = i;
    }
}
for (int i = 0; i < counts.Length; i++)
{
    if (counts[i] >= 3)
    {
        Console.WriteLine($"{(char)('a' + i)}: {new string('#', counts[i])} {counts[i]}");
    }
}
Console.WriteLine($"most frequent: '{(char)('a' + most)}' ({counts[most]} times); every letter used (a pangram): {Array.IndexOf(counts, 0) == -1}");
