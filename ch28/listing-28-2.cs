// Listing 28.2: the enumerator pattern, and what foreach becomes
Countdown countdown = new(3);
foreach (int n in countdown)
{
    Console.Write($"{n} ");
}
Console.WriteLine("liftoff");

// The code the compiler generates for the foreach above, written by hand:
Countdown.Enumerator e = countdown.GetEnumerator();
try
{
    while (e.MoveNext())
    {
        int n = e.Current;                           // a new variable in every iteration
        Console.Write($"{n} ");
    }
}
finally
{
    e.Dispose();                                     // only because Enumerator implements IDisposable
}
Console.WriteLine("liftoff (by hand)");

// break leaves the loop, and the finally block still disposes the enumerator.
foreach (int n in new Countdown(5))
{
    if (n == 3)
    {
        break;
    }
    Console.Write($"{n} ");
}
Console.WriteLine();

// A public Dispose method is not enough: foreach calls it only through IDisposable.
foreach (int n in new Quiet())
{
    Console.Write($"{n} ");
}
Console.WriteLine("(Quiet was not disposed)");

// No interface in sight: a public GetEnumerator whose result has MoveNext and Current is enough.
class Countdown(int start)
{
    public Enumerator GetEnumerator() => new(start);

    public sealed class Enumerator(int start) : IDisposable
    {
        private int current = start + 1;
        public int Current => current;
        public bool MoveNext() => --current > 0;
        public void Dispose() => Console.Write("[disposed] ");
    }
}

class Quiet
{
    public Enumerator GetEnumerator() => new();

    public sealed class Enumerator
    {
        public int Current { get; private set; }
        public bool MoveNext() => ++Current <= 2;
        public void Dispose() => Console.Write("[never printed] ");
    }
}
