// Listing 28.17: a collection whose enumerators are iterators
using System.Collections;

RingBuffer<int> recent = [with(capacity: 3), 1965, 1815, 1854, 1817];   // keeps the last three
Console.Write("oldest first: ");
foreach (int year in recent) Console.Write($"{year} ");
Console.WriteLine();
Console.Write("newest first: ");
foreach (int year in recent.NewestFirst()) Console.Write($"{year} ");
Console.WriteLine();
List<int> copy = [.. recent];                                           // a spread walks GetEnumerator too
Console.WriteLine($"copy: {string.Join(", ", copy)}");

try
{
    foreach (int year in recent)
    {
        recent.Add(year + 100);                                          // a change during the walk
    }
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"changed during foreach: {e.Message}");
}
Console.WriteLine($"after the failed walk: {string.Join(", ", recent)}");

class RingBuffer<T>(int capacity) : IEnumerable<T>
{
    private readonly T[] items = new T[capacity];
    private int start;                                  // the index of the oldest element
    private int version;

    public RingBuffer() : this(16) { }

    public int Count { get; private set; }

    public void Add(T item)
    {
        items[(start + Count) % items.Length] = item;
        if (Count < items.Length)
        {
            Count++;
        }
        else
        {
            start = (start + 1) % items.Length;         // full: the oldest element was overwritten
        }
        version++;
    }

    public IEnumerator<T> GetEnumerator()               // oldest to newest
    {
        int expected = version;
        for (int i = 0; i < Count; i++)
        {
            yield return items[(start + i) % items.Length];
            if (version != expected)                    // checked after each pause, when the caller resumes us
            {
                throw new InvalidOperationException("the buffer changed during the walk");
            }
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public IEnumerable<T> NewestFirst()                 // a second way to walk the same elements
    {
        int expected = version;
        for (int i = Count - 1; i >= 0; i--)
        {
            yield return items[(start + i) % items.Length];
            if (version != expected)
            {
                throw new InvalidOperationException("the buffer changed during the walk");
            }
        }
    }
}
