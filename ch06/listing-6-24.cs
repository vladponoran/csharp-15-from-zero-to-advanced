// Listing 6.24: char, surrogate pairs, Rune and text elements
using System.Globalization;
using System.Text;
Console.OutputEncoding = Encoding.UTF8;

string[] samples = ["A", "é", "e\u0301", "€", "😀", "👍🏽", "👨‍👩‍👧"];
string[] labels = ["A", "e acute", "e + accent", "euro", "grinning face", "thumbs up, tone", "family"];
Console.WriteLine("text            | Length | runes | text elements | UTF-8 bytes");
for (int i = 0; i < samples.Length; i++)
{
    string s = samples[i];
    int runes = 0;
    foreach (Rune r in s.EnumerateRunes())
    {
        runes++;
    }
    int elements = new StringInfo(s).LengthInTextElements;
    int bytes = Encoding.UTF8.GetByteCount(s);
    Console.WriteLine($"{labels[i],-15} | {s.Length,6} | {runes,5} | {elements,13} | {bytes,11}");
}

string smile = "😀";
Console.WriteLine($"smile[0] = U+{(int)smile[0]:X4}, high surrogate: {char.IsHighSurrogate(smile[0])}");
Console.WriteLine($"smile[1] = U+{(int)smile[1]:X4}, low surrogate: {char.IsLowSurrogate(smile[1])}");
Rune rune = Rune.GetRuneAt(smile, 0);
Console.WriteLine($"As a Rune: U+{rune.Value:X}, {rune.Utf16SequenceLength} UTF-16 units, {rune.Utf8SequenceLength} UTF-8 bytes");

string family = "👨‍👩‍👧";
Console.Write("Runes of the family emoji:");
foreach (Rune r in family.EnumerateRunes())
{
    Console.Write($" U+{r.Value:X}");
}
Console.WriteLine();
Console.WriteLine($"Substring(0, 1) of the smile is a broken half: {char.IsSurrogate(smile.Substring(0, 1)[0])}");
