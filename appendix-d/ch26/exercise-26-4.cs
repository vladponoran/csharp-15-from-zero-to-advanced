// Exercise 26.4: a least-recently-used cache
var cache = new LruCache<string, int>(3);
cache.Put("Dune", 1965);
cache.Put("Emma", 1815);
cache.Put("Walden", 1854);
Console.WriteLine($"start:          {cache}");
Console.WriteLine($"get Dune:       {cache.TryGet("Dune", out int year)} {year} -> {cache}");
cache.Put("Ulysses", 1922);                          // full: Emma, the least recently used, goes
Console.WriteLine($"put Ulysses:    {cache}");
Console.WriteLine($"get Emma:       {cache.TryGet("Emma", out _)}");
cache.Put("Walden", 1855);                           // an update counts as a use
Console.WriteLine($"update Walden:  {cache}");
Console.WriteLine($"evicted so far: {cache.Evictions}");

sealed class LruCache<TKey, TValue>(int capacity) where TKey : notnull
{
    private readonly Dictionary<TKey, LinkedListNode<(TKey Key, TValue Value)>> index = new(capacity);
    private readonly LinkedList<(TKey Key, TValue Value)> order = new();   // most recent first

    public int Evictions { get; private set; }

    public bool TryGet(TKey key, out TValue value)
    {
        if (index.TryGetValue(key, out var node))
        {
            order.Remove(node);                      // O(1): the node is known
            order.AddFirst(node);
            value = node.Value.Value;
            return true;
        }
        value = default!;
        return false;
    }

    public void Put(TKey key, TValue value)
    {
        if (index.TryGetValue(key, out var node))
        {
            order.Remove(node);
        }
        else if (index.Count == capacity)
        {
            LinkedListNode<(TKey Key, TValue Value)> last = order.Last!;
            order.RemoveLast();
            index.Remove(last.Value.Key);
            Evictions++;
        }
        index[key] = order.AddFirst((key, value));
    }

    public override string ToString()
    {
        var parts = new List<string>();
        foreach (var (key, value) in order)
        {
            parts.Add($"{key}={value}");
        }
        return string.Join(", ", parts);
    }
}
