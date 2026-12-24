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
    private TItem[] items = new TItem[4];
    private int count;

    public int Count => count;

    public TItem this[int index] =>
        (uint)index < (uint)count ? items[index] : throw new ArgumentOutOfRangeException(nameof(index));

    public Result<TItem> Add(TItem item)
    {
        if (IndexOf(item.Key) >= 0)
        {
            return new Problem($"an item with the key {item.Key} already exists");
        }
        if (count == items.Length)
        {
            Array.Resize(ref items, count * 2);
        }
        items[count++] = item;
        return item;
    }

    public Result<TItem> Find(TKey key)
    {
        int index = IndexOf(key);
        return index >= 0 ? items[index] : new Problem($"no item with the key {key}");
    }

    public bool Remove(TKey key)
    {
        int index = IndexOf(key);
        if (index < 0)
        {
            return false;
        }
        Array.Copy(items, index + 1, items, index, count - index - 1);
        items[--count] = null!;
        return true;
    }

    public TItem[] ToArray() => items[..count];

    private int IndexOf(TKey key)
    {
        for (int i = 0; i < count; i++)
        {
            if (items[i].Key.Equals(key))
            {
                return i;
            }
        }
        return -1;
    }
}
