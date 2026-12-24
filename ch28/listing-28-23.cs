// Listing 28.23: infinite sequences
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

foreach (int n in Infinite.Naturals())
{
    if (n > 5) break;                                    // the consumer decides when to stop
    Console.Write($"{n} ");
}
Console.WriteLine();

Console.WriteLine(string.Join(" ", Infinite.TakeFirst(Infinite.Fibonacci(), 12)));

int index = 0;
long last = 0;
try
{
    foreach (long f in Infinite.Fibonacci())
    {
        index++;
        last = f;
    }
}
catch (OverflowException)
{
    Console.WriteLine($"overflow after element {index}: {last:N0}");
}

Console.WriteLine(string.Join(" ", Infinite.TakeFirst(Infinite.Cycle(["Ana", "Ion", "Maria"]), 7)));

static class Infinite
{
    public static IEnumerable<int> Naturals()
    {
        int n = 1;
        while (true)
        {
            yield return n++;                            // no end: only the consumer can stop it
        }
    }

    public static IEnumerable<long> Fibonacci()
    {
        long current = 0, next = 1;
        while (true)
        {
            yield return current;
            (current, next) = (next, checked(current + next));   // overflow is reported, not hidden
        }
    }

    public static IEnumerable<T> Cycle<T>(T[] items)
    {
        if (items.Length == 0)
        {
            yield break;                                 // an empty cycle would loop forever without yielding
        }
        while (true)
        {
            foreach (T item in items)
            {
                yield return item;
            }
        }
    }

    public static IEnumerable<T> TakeFirst<T>(IEnumerable<T> source, int count)
    {
        if (count <= 0)
        {
            yield break;
        }
        foreach (T item in source)
        {
            yield return item;
            if (--count == 0)
            {
                yield break;                             // stop before asking the source for one more
            }
        }
    }
}
