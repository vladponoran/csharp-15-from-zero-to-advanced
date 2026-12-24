// Listing 23.13: an extension block with properties and methods
string raw = "   the   left hand of   darkness  ";
string? missing = null;

Console.WriteLine($"[{raw.Squeezed}]");                     // an extension property
Console.WriteLine($"words: {raw.WordCount}, initials: {raw.Squeezed.Initials}");
Console.WriteLine($"[{raw.Squeezed.Truncate(15)}]");        // an extension method
Console.WriteLine($"blank: {"   ".IsBlank}, {raw.IsBlank}, {missing.IsBlank}");

static class TextExtensions
{
    // The receiver: every member of the block extends string, and calls it text
    extension(string text)
    {
        public string Squeezed =>
            string.Join(' ', text.Split(' ', StringSplitOptions.RemoveEmptyEntries));

        public int WordCount => text.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;

        public string Initials
        {
            get
            {
                string result = "";
                foreach (string word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                {
                    result += char.ToUpperInvariant(word[0]);
                }
                return result;
            }
        }

        public string Truncate(int max) =>
            text.Length <= max ? text : text[..(max - 3)] + "...";
    }

    // A second block, with a nullable receiver, for members that accept null
    extension(string? text)
    {
        public bool IsBlank => text is null || text.Trim().Length == 0;
    }
}
