// Listing 27.5: three ways to expose a list, and how callers get around two of them
var history = new History();
history.Borrow("Dune");
history.Borrow("Emma");

history.Open.Clear();                                       // 1. the list itself: anyone can change it
Console.WriteLine($"after Clear:    {history.Count} titles");

history.Borrow("Dune");
history.Borrow("Emma");
IReadOnlyList<string> typed = history.Typed;                // 2. the list, typed as an interface
Console.WriteLine($"typed:          {typed.Count} titles, it is a {typed.GetType().Name}");
if (typed is List<string> sneaky)                           // a cast back to the real type
{
    sneaky.Add("(forged)");
}
Console.WriteLine($"after the cast: {string.Join(", ", history.Typed)}");

IReadOnlyList<string> copy = history.Copy;                  // 3. a copy: safe, but O(n) every time
Console.WriteLine($"the copy:       a {copy.GetType().Name}, is a List: {copy is List<string>}");
try
{
    ((List<string>)copy).Add("(lost)");
}
catch (InvalidCastException e)
{
    Console.WriteLine($"cast:           {e.GetType().Name}");
}
Console.WriteLine($"same object:    {ReferenceEquals(history.Copy, history.Copy)}");

class History
{
    private readonly List<string> titles = [];

    public void Borrow(string title) => titles.Add(title);
    public int Count => titles.Count;

    public List<string> Open => titles;                     // the field itself
    public IReadOnlyList<string> Typed => titles;           // the same object, a narrower type
    public IReadOnlyList<string> Copy => [.. titles];       // a new list for every call
}
