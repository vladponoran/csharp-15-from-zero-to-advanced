// Exercise 24.1: a ring buffer that keeps the most recent items
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

var recent = new RingBuffer<string>(3);
string[] visits = ["Dune", "Emma", "Walden", "Beloved", "Middlemarch"];
foreach (string title in visits)
{
    recent.Add(title);
    Console.WriteLine($"after {title,-11}: [{string.Join(", ", recent.ToArray())}], newest {recent.Newest}");
}

var temperatures = new RingBuffer<double>(2);
temperatures.Add(19.5);
temperatures.Add(21);
temperatures.Add(23.25);
Console.WriteLine($"temperatures: {string.Join(" ", temperatures.ToArray())}, full: {temperatures.IsFull}");

try
{
    _ = new RingBuffer<int>(3).Newest;
}
catch (InvalidOperationException e)
{
    Console.WriteLine(e.Message);
}

class RingBuffer<T>
{
    private readonly T[] items;
    private int start;                              // index of the oldest item
    private int count;

    public RingBuffer(int capacity)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(capacity, 1);
        items = new T[capacity];
    }

    public int Count => count;
    public int Capacity => items.Length;
    public bool IsFull => count == items.Length;

    public T Newest => count > 0
        ? items[(start + count - 1) % items.Length]
        : throw new InvalidOperationException("The buffer is empty.");

    public void Add(T item)
    {
        if (IsFull)
        {
            items[start] = item;                    // overwrite the oldest
            start = (start + 1) % items.Length;
        }
        else
        {
            items[(start + count) % items.Length] = item;
            count++;
        }
    }

    public T[] ToArray()
    {
        var result = new T[count];
        for (int i = 0; i < count; i++)
        {
            result[i] = items[(start + i) % items.Length];
        }
        return result;
    }
}
