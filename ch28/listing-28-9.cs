// Listing 28.9: GetEnumerator as an extension member
foreach (int year in 1965..1970)                       // Range has no GetEnumerator; the extension supplies it
{
    Console.Write($"{year} ");
}
Console.WriteLine();

try
{
    foreach (int i in ..^1) Console.Write(i);
}
catch (ArgumentException e)
{
    Console.WriteLine(e.Message);
}

// An enumerator that has already moved can be finished with foreach.
List<string> queue = ["header", "Dune", "Emma", "Walden"];
IEnumerator<string> cursor = queue.GetEnumerator();
cursor.MoveNext();
Console.WriteLine($"skipped: {cursor.Current}");
foreach (string title in cursor)                       // continues from where the cursor is
{
    Console.Write($"{title} ");
}
Console.WriteLine();

static class ForeachExtensions
{
    extension(Range range)
    {
        public RangeEnumerator GetEnumerator()
        {
            if (range.Start.IsFromEnd || range.End.IsFromEnd)
            {
                throw new ArgumentException($"{range} counts from the end, which a range of numbers cannot do");
            }
            return new RangeEnumerator(range.Start.Value, range.End.Value);
        }
    }

    extension<T>(IEnumerator<T> enumerator)
    {
        public IEnumerator<T> GetEnumerator() => enumerator;
    }
}

struct RangeEnumerator(int start, int end)                // a struct, like List<T>.Enumerator
{
    private int current = start - 1;
    public readonly int Current => current;
    public bool MoveNext() => ++current < end;
}
