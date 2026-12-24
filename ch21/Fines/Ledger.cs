// Ledger.cs: the fines of a library, with operators and indexers
sealed class Ledger
{
    private Fine[] fines = [];

    public int Count => fines.Length;

    public Fine this[int index] => fines[index];

    // the total that one reader owes
    public Money this[string reader]
    {
        get
        {
            Money total = Money.Zero;
            foreach (Fine fine in fines)
                if (string.Equals(fine.Reader, reader, StringComparison.OrdinalIgnoreCase))
                    total += fine.Amount;
            return total;
        }
    }

    public Money Total
    {
        get
        {
            Money total = Money.Zero;
            foreach (Fine fine in fines) total += fine.Amount;
            return total;
        }
    }

    // C# 14: ledger += fine adds to this ledger, without creating a new one
    public void operator +=(Fine fine)
    {
        if (Array.IndexOf(fines, fine) >= 0)
            throw new ArgumentException($"Already recorded: {fine.Reader}, {fine.Item}.");
        fines = [.. fines, fine];
    }

    // ledger -= fine removes an equal fine (records compare by value)
    public void operator -=(Fine fine)
    {
        int index = Array.IndexOf(fines, fine);
        if (index < 0) throw new ArgumentException($"Not recorded: {fine.Reader}, {fine.Item}.");
        fines = [.. fines[..index], .. fines[(index + 1)..]];
    }

    public Fine[] Sorted(IComparer<Fine> order)
    {
        Fine[] copy = [.. fines];
        Array.Sort(copy, order);
        return copy;
    }
}
