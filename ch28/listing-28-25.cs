// Listing 28.25: stages that must buffer, and why the order of the stages matters
IEnumerable<int> reversed = Stages.Range(1, 6).Reversed();
foreach (int n in reversed)
{
    Console.Write($"{n} ");
}
Console.WriteLine();

Console.WriteLine($"last 3 of 1..1000: {string.Join(" ", Stages.Range(1, 1000).LastOf(3))}");

Stages.Calls = 0;
foreach (int n in Stages.Range(1, 10).Expensive().Evens()) { }
Console.WriteLine($"expensive, then evens: {Stages.Calls} expensive calls");

Stages.Calls = 0;
foreach (int n in Stages.Range(1, 10).Evens().Expensive()) { }
Console.WriteLine($"evens, then expensive: {Stages.Calls} expensive calls");

static class Stages
{
    public static int Calls;

    public static IEnumerable<int> Range(int from, int to)
    {
        for (int n = from; n <= to; n++)
        {
            yield return n;
        }
    }

    extension(IEnumerable<int> source)
    {
        public IEnumerable<int> Evens()
        {
            foreach (int n in source)
            {
                if (n % 2 == 0) yield return n;
            }
        }

        public IEnumerable<int> Expensive()
        {
            foreach (int n in source)
            {
                Calls++;                                  // imagine a slow computation
                yield return n * n * n;
            }
        }
    }

    extension<T>(IEnumerable<T> source)
    {
        public IEnumerable<T> Reversed()
        {
            var buffer = new Stack<T>();
            foreach (T item in source)                    // the whole source, before the first result
            {
                buffer.Push(item);
            }
            Console.Write($"(buffered {buffer.Count}) ");
            while (buffer.TryPop(out T? item))
            {
                yield return item;
            }
        }

        public IEnumerable<T> LastOf(int count)
        {
            if (count <= 0) yield break;
            var window = new Queue<T>(count);
            foreach (T item in source)                    // keeps at most count elements in memory
            {
                if (window.Count == count) window.Dequeue();
                window.Enqueue(item);
            }
            foreach (T item in window)
            {
                yield return item;
            }
        }
    }
}
