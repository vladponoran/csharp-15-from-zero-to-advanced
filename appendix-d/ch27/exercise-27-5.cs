// Exercise 27.5: a ring buffer that collection expressions can create
using System.Collections;

RingBuffer<int> lastThree = [with(capacity: 3), 1965, 1815, 1854, 1817, 1922];
Console.WriteLine($"last three: {string.Join(", ", lastThree)} (Count {lastThree.Count})");

RingBuffer<string> events = [with(capacity: 2)];
events.Add("lent Dune");
Console.WriteLine($"events:     {string.Join(" | ", events)}");
events.Add("returned Dune");
events.Add("lent Emma");
Console.WriteLine($"events:     {string.Join(" | ", events)}");

RingBuffer<int> defaultSize = [1, 2, 3];
Console.WriteLine($"default:    {string.Join(", ", defaultSize)} (Capacity {defaultSize.Capacity})");

class RingBuffer<T> : IEnumerable<T>
{
    private readonly T[] slots;
    private int start;                                         // the index of the oldest element

    public RingBuffer() : this(16) { }

    public RingBuffer(int capacity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(capacity);
        slots = new T[capacity];
    }

    public int Capacity => slots.Length;
    public int Count { get; private set; }

    public void Add(T item)
    {
        if (Count < slots.Length)
        {
            slots[(start + Count) % slots.Length] = item;
            Count++;
        }
        else
        {
            slots[start] = item;                               // overwrite the oldest
            start = (start + 1) % slots.Length;
        }
    }

    public IEnumerator<T> GetEnumerator()
    {
        var ordered = new List<T>(Count);                      // oldest first
        for (int i = 0; i < Count; i++)
        {
            ordered.Add(slots[(start + i) % slots.Length]);
        }
        return ordered.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
