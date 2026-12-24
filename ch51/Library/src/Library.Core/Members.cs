using System.Collections.ObjectModel;

namespace Library;

public sealed class MemberList : Collection<Member>
{
    private readonly HashSet<int> ids = [];

    public MemberList() : this(int.MaxValue) { }

    public MemberList(int limit)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(limit);
        Limit = limit;
    }

    public int Limit { get; }

    public bool HasNumber(int id) => ids.Contains(id);

    protected override void InsertItem(int index, Member item)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (Count == Limit)
        {
            throw new InvalidOperationException($"the list is full ({Limit} members)");
        }
        if (!ids.Add(item.Id))
        {
            throw new ArgumentException($"member #{item.Id} is already in the list", nameof(item));
        }
        base.InsertItem(index, item);
    }

    protected override void SetItem(int index, Member item)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (item.Id != this[index].Id && ids.Contains(item.Id))
        {
            throw new ArgumentException($"member #{item.Id} is already in the list", nameof(item));
        }
        ids.Remove(this[index].Id);
        ids.Add(item.Id);
        base.SetItem(index, item);
    }

    protected override void RemoveItem(int index)
    {
        ids.Remove(this[index].Id);
        base.RemoveItem(index);
    }

    protected override void ClearItems()
    {
        ids.Clear();
        base.ClearItems();
    }
}
