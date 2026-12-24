// Listing 27.20: a collection class that collection expressions can create
using System.Collections;

ReadingList summer = [with(limit: 3), "Dune", "Emma"];     // ReadingList(int limit), then Add twice
ReadingList empty = [];                                     // ReadingList(), the default limit
ReadingList older = new() { "Walden", "Persuasion" };       // a collection initializer: the same Add
ReadingList merged = [with(limit: 5), .. summer, .. older]; // spreads walk the two lists with foreach

Console.WriteLine($"summer: {summer} (limit {summer.Limit})");
Console.WriteLine($"empty:  {empty} (limit {empty.Limit})");
Console.WriteLine($"merged: {merged}");
try
{
    ReadingList tooLong = [with(limit: 2), "Dune", "Emma", "Walden"];
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"too long: {e.Message}");
}

foreach (string title in summer)                            // GetEnumerator makes foreach work
{
    Console.Write($"<{title}> ");
}
Console.WriteLine();

class ReadingList : IEnumerable<string>
{
    private readonly List<string> titles = [];

    public ReadingList() : this(10) { }

    public ReadingList(int limit)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(limit);
        Limit = limit;
    }

    public int Limit { get; }
    public int Count => titles.Count;

    public void Add(string title)                            // the method that the compiler looks for
    {
        if (titles.Count == Limit)
        {
            throw new InvalidOperationException($"a reading list of {Limit} is full");
        }
        titles.Add(title);
    }

    public IEnumerator<string> GetEnumerator() => titles.GetEnumerator();   // the list's enumerator
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();              // the non-generic version

    public override string ToString() => titles.Count == 0 ? "(nothing)" : string.Join(", ", titles);
}
