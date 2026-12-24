namespace Library;

public interface IKeyOf<TKey, TItem>
{
    TKey KeyOf(TItem item);
}

public sealed class KeyedStore<TKey, TItem>(IKeyOf<TKey, TItem> keys)
{
    private TItem[] items = new TItem[4];
    private int count;

    public int Count => count;

    public Result<TItem> Add(TItem item)
    {
        TKey key = keys.KeyOf(item);
        if (IndexOf(key) >= 0)
        {
            return new Problem($"an item with the key {key} already exists");
        }
        if (count == items.Length)
        {
            Array.Resize(ref items, items.Length * 2);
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
        items[--count] = default!;
        return true;
    }

    public TItem[] ToArray() => items[..count];

    private int IndexOf(TKey key)
    {
        for (int i = 0; i < count; i++)
        {
            if (EqualityComparer<TKey>.Default.Equals(keys.KeyOf(items[i]), key))
            {
                return i;
            }
        }
        return -1;
    }
}
