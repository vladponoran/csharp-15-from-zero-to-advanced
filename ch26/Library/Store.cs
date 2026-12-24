namespace Library;

public interface IReadOnlyStore<out TItem>
{
    int Count { get; }
    TItem this[int index] { get; }
}

public sealed class KeyedStore<TKey, TItem> : IReadOnlyStore<TItem>
    where TKey : notnull, IEquatable<TKey>
    where TItem : class, IHasKey<TKey>
{
    private readonly List<TItem> items = [];                    // the order of arrival
    private readonly Dictionary<TKey, TItem> byKey = [];        // fast lookups by key

    public int Count => items.Count;

    public TItem this[int index] => items[index];               // List<T> checks the index

    public Result<TItem> Add(TItem item)
    {
        if (!byKey.TryAdd(item.Key, item))                     // one lookup: test and add
        {
            return new Problem($"an item with the key {item.Key} already exists");
        }
        items.Add(item);
        return item;
    }

    public Result<TItem> Find(TKey key) =>
        byKey.TryGetValue(key, out TItem? item) ? item : new Problem($"no item with the key {key}");

    public bool Remove(TKey key)
    {
        if (!byKey.Remove(key, out TItem? item))
        {
            return false;
        }
        items.Remove(item);                                     // O(n), but removals are rare
        return true;
    }

    public List<TItem> Snapshot() => [.. items];               // a copy: callers cannot change the store
}
