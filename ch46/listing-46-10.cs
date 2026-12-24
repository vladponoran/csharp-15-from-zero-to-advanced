// Listing 46.10: Dispose for things that are not files
var bell = new Bell();
using (bell.Subscribe(name => Console.WriteLine($"  Ana hears: {name}")))
{
    bell.Ring("the library closes");
}
bell.Ring("nobody listens any more");
Console.WriteLine($"listeners: {bell.Listeners}");

// An enumerator that is moved by hand has to be disposed of by hand
using (IEnumerator<string> titles = Titles().GetEnumerator())
{
    titles.MoveNext();
    Console.WriteLine($"only the first title: {titles.Current}");
}

// A setting that applies to a block
Console.WriteLine("a list:");
using (new Indent("  - "))
{
    Indent.Write("Dune");
    using (new Indent("  "))
    {
        Indent.Write("a second copy");
    }
    Indent.Write("Emma");
}
Indent.Write("the end");

static IEnumerable<string> Titles()
{
    try
    {
        yield return "Dune";
        yield return "Emma";
    }
    finally
    {
        Console.WriteLine("  the iterator cleans up");
    }
}

sealed class Bell
{
    private Action<string>? heard;

    public int Listeners => heard?.GetInvocationList().Length ?? 0;

    public void Ring(string message) => heard?.Invoke(message);

    public IDisposable Subscribe(Action<string> listener)
    {
        heard += listener;
        return new Subscription(() => heard -= listener);
    }

    private sealed class Subscription(Action end) : IDisposable
    {
        private Action? end = end;

        public void Dispose() => Interlocked.Exchange(ref end, null)?.Invoke();       // at most once, on whatever thread
    }
}

sealed class Indent : IDisposable
{
    private static string current = "";
    private readonly string before = current;

    public Indent(string text) => current += text;

    public static void Write(string text) => Console.WriteLine(current + text);

    public void Dispose() => current = before;
}
