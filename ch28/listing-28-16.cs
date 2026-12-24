// Listing 28.16: checking the arguments of an iterator at the right moment
IEnumerable<int> late = Sequences.EveryNthLate(1815, 1830, step: 0);   // no exception yet
Console.WriteLine("EveryNthLate returned without complaint");
try
{
    foreach (int year in late)                                          // the check runs only now
    {
        Console.Write($"{year} ");
    }
}
catch (ArgumentOutOfRangeException e)
{
    Console.WriteLine($"while walking: {e.Message}");
}

try
{
    IEnumerable<int> early = Sequences.EveryNth(1815, 1830, step: 0);  // the check runs in the call
    Console.WriteLine("never printed");
}
catch (ArgumentOutOfRangeException e)
{
    Console.WriteLine($"in the call:   {e.Message}");
}

foreach (int year in Sequences.EveryNth(1815, 1830, step: 5))
{
    Console.Write($"{year} ");
}
Console.WriteLine();

static class Sequences
{
    // An iterator: even the first line waits for the first MoveNext.
    public static IEnumerable<int> EveryNthLate(int from, int to, int step)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(step);
        for (int value = from; value <= to; value += step)
        {
            yield return value;
        }
    }

    // An ordinary method that checks its arguments, then returns an iterator written as a local function.
    public static IEnumerable<int> EveryNth(int from, int to, int step)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(step);
        return Walk(from, to, step);

        static IEnumerable<int> Walk(int from, int to, int step)
        {
            for (int value = from; value <= to; value += step)
            {
                yield return value;
            }
        }
    }
}
