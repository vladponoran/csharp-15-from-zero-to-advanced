// Listing 25.31: a ref struct as a type argument, with allows ref struct
Fragment title = new("Dune, by Frank Herbert", 0, 4);    // a view of the first four characters
Word author = new("Herbert");

Console.WriteLine($"{Text.Show(title)}: {Text.Vowels(title)} vowels");
Console.WriteLine($"{Text.Show(author)}: {Text.Vowels(author)} vowels");
Console.WriteLine($"type names: {Text.NameOf<Fragment>()}, {Text.NameOf<Word>()}");
// Text.Strict(title);                                  // error CS9244: Fragment is a ref struct

static class Text
{
    public static int Vowels<T>(T part) where T : ITextPart, allows ref struct
    {
        int count = 0;
        for (int i = 0; i < part.Length; i++)          // interface members, called without boxing
        {
            if ("aeiouAEIOU".Contains(part[i]))
            {
                count++;
            }
        }
        return count;
    }

    public static string Show<T>(T part) where T : ITextPart, allows ref struct
    {
        char[] letters = new char[part.Length];
        for (int i = 0; i < letters.Length; i++)
        {
            letters[i] = part[i];
        }
        return $"'{new string(letters)}' ({typeof(T).Name})";
    }

    public static string NameOf<T>() where T : allows ref struct => typeof(T).Name;

    public static int Strict<T>(T part) where T : ITextPart => part.Length;   // no allows ref struct
}

interface ITextPart
{
    int Length { get; }
    char this[int index] { get; }
}

ref struct Fragment(string text, int start, int length) : ITextPart
{
    public int Length => length;
    public char this[int index] => text[start + index];
}

class Word(string text) : ITextPart
{
    public int Length => text.Length;
    public char this[int index] => text[index];
}
