// Listing 23.15: the receiver and the nullability analysis
string? title = FindTitle(42);                  // null: there is no book 42

// The receiver of LetterCount is string, not string?: the analysis warns
try
{
    Console.WriteLine($"letters: {title.LetterCount}");
}
catch (NullReferenceException e)
{
    string frame = e.StackTrace!.Split('\n')[0].Trim();
    int position = frame.IndexOf(" in ");
    Console.WriteLine($"NullReferenceException {(position >= 0 ? frame[..position] : frame)}");
}

// Two ways to call it correctly on a string that may be null
Console.WriteLine($"with ?.: {title?.LetterCount ?? 0}");
Console.WriteLine($"blank:   {title.IsBlank}");

static string? FindTitle(int id) => id == 1 ? "Dune" : null;

static class TextExtensions
{
    extension(string text)
    {
        public int LetterCount
        {
            get
            {
                int count = 0;
                foreach (char c in text)           // throws when text is null
                {
                    if (char.IsLetter(c)) count++;
                }
                return count;
            }
        }
    }

    extension(string? text)
    {
        public bool IsBlank => text is null || text.Trim().Length == 0;
    }
}
