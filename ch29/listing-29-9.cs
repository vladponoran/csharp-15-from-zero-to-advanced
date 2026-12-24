// Listing 29.9: when Func and Action are not enough, and a factory instead of new()
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;   // "3.5" means three and a half

// 1. out and ref parameters need a delegate type of your own.
TryParser<int> parseInt = int.TryParse;              // picks the overload (string?, out int)
TryParser<double> parseDouble = double.TryParse;
Console.WriteLine($"{Describe("42", parseInt)} | {Describe("4x2", parseInt)} | {Describe("3.5", parseDouble)}");

// 2. Func and Action accept ref struct type arguments (allows ref struct).
Func<ReadOnlySpan<char>, int> countVowels = CountVowels;
ReadOnlySpan<char> word = "Middlemarch".AsSpan(0, 6);
Console.WriteLine($"vowels in \"{word}\": {countVowels(word)}");

// 3. A factory delegate: more flexible than the new() constraint of section 25.1.
List<Shelf> shelves = Fill(3, MakeShelf);            // Shelf has no parameterless constructor
Console.WriteLine(string.Join(", ", shelves));

static string Describe<T>(string text, TryParser<T> parser) =>
    parser(text, out T value) ? $"{typeof(T).Name} {value}" : $"'{text}' is not a {typeof(T).Name}";

static int CountVowels(ReadOnlySpan<char> text)
{
    int count = 0;
    foreach (char c in text)
    {
        if ("aeiouAEIOU".Contains(c))
        {
            count++;
        }
    }
    return count;
}

static List<T> Fill<T>(int count, Func<int, T> create)
{
    List<T> items = new(count);
    for (int i = 0; i < count; i++)
    {
        items.Add(create(i));                        // the caller decides how an item is made
    }
    return items;
}

static Shelf MakeShelf(int index) => new($"S{index + 1}", Capacity: 40);

delegate bool TryParser<T>(string? text, out T value);

record Shelf(string Code, int Capacity)
{
    public override string ToString() => $"{Code}/{Capacity}";
}
