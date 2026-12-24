// Listing 28.10: iterator methods with yield return and yield break
foreach (int n in Sequences.Countdown(3))
{
    Console.Write($"{n} ");
}
Console.WriteLine("liftoff");

foreach (int year in Sequences.YearsUntil(1815, 1817))
{
    Console.Write($"{year} ");
}
Console.WriteLine();

foreach (string word in Sequences.WordsBefore("the end of the story", "of"))
{
    Console.Write($"[{word}] ");
}
Console.WriteLine();

foreach (int n in new Countdown(2))                           // a class whose GetEnumerator is an iterator
{
    Console.Write($"{n} ");
}
Console.WriteLine("liftoff");

IEnumerable<int> sequence = Sequences.Countdown(3);
Console.WriteLine($"Countdown returned a {sequence.GetType().Name}");
Console.WriteLine($"GetEnumerator returned a {new Countdown(2).GetEnumerator().GetType().Name}");

static class Sequences
{
    public static IEnumerable<int> Countdown(int start)
    {
        for (int n = start; n > 0; n--)
        {
            yield return n;                                   // hand out n, and pause here
        }
    }                                                         // reaching the end finishes the sequence

    public static IEnumerable<int> YearsUntil(int first, int last)
    {
        yield return first;                                   // several yield statements in a row
        if (first == last)
        {
            yield break;                                      // finish now, nothing more to hand out
        }
        for (int year = first + 1; year <= last; year++)
        {
            yield return year;
        }
    }

    public static IEnumerable<string> WordsBefore(string text, string stop)
    {
        foreach (string word in text.Split(' '))
        {
            if (word == stop)
            {
                yield break;                                  // leaves the loop and the method
            }
            yield return word;
        }
    }
}

class Countdown(int start)
{
    public IEnumerator<int> GetEnumerator()                   // an iterator can also return IEnumerator<T>
    {
        for (int n = start; n > 0; n--)
        {
            yield return n;
        }
    }
}
