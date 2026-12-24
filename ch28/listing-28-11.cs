// Listing 28.11: an iterator, and the state machine that the compiler makes of it
using System.Collections;

Console.WriteLine("iterator:");
foreach (string line in Greetings("Ana"))
{
    Console.WriteLine($"  got: {line}");
}

Console.WriteLine("state machine written by hand:");
foreach (string line in new GreetingsMachine("Ana"))
{
    Console.WriteLine($"  got: {line}");
}

static IEnumerable<string> Greetings(string name)
{
    Console.WriteLine("  (start)");
    yield return $"Hello, {name}";
    Console.WriteLine("  (between)");
    yield return $"Goodbye, {name}";
    Console.WriteLine("  (end)");
}

// Roughly what the compiler generates for Greetings: one class that is both the sequence and its cursor.
sealed class GreetingsMachine(string name) : IEnumerable<string>, IEnumerator<string>
{
    private int state = -2;              // -2: not walked yet; 0: at the start; 1, 2: after a yield; -1: finished
    private string current = "";

    public string Current => current;
    object IEnumerator.Current => current;

    public IEnumerator<string> GetEnumerator()
    {
        if (state == -2)
        {
            state = 0;                   // the first walk reuses this object
            return this;
        }
        return new GreetingsMachine(name) { state = 0 };   // later walks get a fresh copy
    }
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public bool MoveNext()
    {
        switch (state)
        {
            case 0:                      // the code before the first yield return
                Console.WriteLine("  (start)");
                current = $"Hello, {name}";
                state = 1;
                return true;
            case 1:                      // the code between the two yield returns
                Console.WriteLine("  (between)");
                current = $"Goodbye, {name}";
                state = 2;
                return true;
            case 2:                      // the code after the last yield return
                Console.WriteLine("  (end)");
                state = -1;
                return false;
            default:                     // finished, or never started: nothing more
                return false;
        }
    }

    public void Reset() => throw new NotSupportedException();
    public void Dispose() => state = -1;
}
