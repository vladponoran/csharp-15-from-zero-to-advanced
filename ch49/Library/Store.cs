using System.Collections;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace Library;

public sealed class KeyedStore<TKey, TItem> : IReadOnlyList<TItem>
    where TKey : notnull, IEquatable<TKey>
    where TItem : class, IHasKey<TKey>
{
    private readonly List<TItem> items = [];                    // the order of arrival
    private readonly Dictionary<TKey, TItem> byKey = [];        // fast lookups by key

    public KeyedStore() => ByKey = byKey.AsReadOnly();         // one view, created once

    public int Count => items.Count;

    public TItem this[int index] => items[index];               // List<T> checks the index

    public ReadOnlyDictionary<TKey, TItem> ByKey { get; }       // a live view: no copy, no changes

    // Before an item is removed: any listener may refuse it.
    public event EventHandler<RemovingEventArgs<TItem>>? Removing;

    public Result<TItem> Add(TItem item)
    {
        if (!byKey.TryAdd(item.Key, item))
        {
            return new Problem($"an item with the key {item.Key} already exists");
        }
        items.Add(item);
        return item;
    }

    public Result<TItem> Find(TKey key) =>
        byKey.TryGetValue(key, out TItem? item) ? item : new Problem($"no item with the key {key}");

    public Result<TItem> Remove(TKey key)
    {
        if (!byKey.TryGetValue(key, out TItem? item))
        {
            return new Problem($"no item with the key {key}");
        }
        var request = new RemovingEventArgs<TItem>(item);
        Removing?.Invoke(this, request);
        if (request.Cancel)
        {
            return new Problem($"{item} stays in the store: {request.Reason ?? "refused"}");
        }
        byKey.Remove(key);
        items.Remove(item);                                     // O(n), but removals are rare
        return item;
    }

    // foreach over a KeyedStore uses this method: a struct enumerator, no allocation.
    public List<TItem>.Enumerator GetEnumerator() => items.GetEnumerator();

    // Code that sees the store as IEnumerable<TItem> uses these, and gets a boxed enumerator.
    IEnumerator<TItem> IEnumerable<TItem>.GetEnumerator() => items.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => items.GetEnumerator();

    public IEnumerable<TItem> NewestFirst()                     // a second order, written as an iterator
    {
        int count = items.Count;
        for (int i = count - 1; i >= 0; i--)
        {
            if (items.Count != count)
            {
                throw new InvalidOperationException("the store changed during the walk");
            }
            yield return items[i];
        }
    }
}

public sealed class RemovingEventArgs<TItem>(TItem item) : CancelEventArgs
{
    public TItem Item { get; } = item;
    public string? Reason { get; set; }                         // why a listener said no
}
