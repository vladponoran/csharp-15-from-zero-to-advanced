// Exercise 16.4: a bounded log built by composition
BoundedLog log = new BoundedLog(capacity: 3);
string[] events = ["start", "login ana", "search dune", "borrow dune", "logout ana"];
foreach (string message in events)
{
    log.Add(message);
    Console.WriteLine($"added \"{message}\", count {log.Count}");
}
Console.WriteLine($"latest 2: {string.Join(" | ", log.Latest(2))}");
Console.WriteLine($"latest 5: {string.Join(" | ", log.Latest(5))}");

// BoundedLog : MessageStore would be wrong: callers could call Append, RemoveAt and Clear
// directly, bypassing the capacity rule, and Get would expose the internal order of storage.
// A bounded log is not a general store; it uses one.
class MessageStore
{
    private string[] items = new string[4];

    public int Count { get; private set; }

    public void Append(string item)
    {
        if (Count == items.Length)
        {
            Array.Resize(ref items, items.Length * 2);
        }
        items[Count] = item;
        Count++;
    }

    public void RemoveAt(int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, Count);
        Array.Copy(items, index + 1, items, index, Count - index - 1);
        Count--;
        items[Count] = null!;                       // release the reference
    }

    public void Clear()
    {
        Array.Clear(items, 0, Count);
        Count = 0;
    }

    public string Get(int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, Count);
        return items[index];
    }
}

class BoundedLog
{
    private readonly MessageStore store = new MessageStore();

    public BoundedLog(int capacity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(capacity);
        Capacity = capacity;
    }

    public int Capacity { get; }
    public int Count => store.Count;

    public void Add(string message)
    {
        if (store.Count == Capacity)
        {
            store.RemoveAt(0);                      // drop the oldest message
        }
        store.Append(message);
    }

    public string[] Latest(int count)
    {
        int taken = Math.Min(count, store.Count);
        string[] result = new string[taken];
        for (int i = 0; i < taken; i++)
        {
            result[i] = store.Get(store.Count - 1 - i);   // newest first
        }
        return result;
    }
}
