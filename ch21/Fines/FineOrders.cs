// FineOrders.cs: two orders for fines, outside the Fine record
sealed class ByAmountDescending : IComparer<Fine>
{
    public int Compare(Fine? x, Fine? y)
    {
        if (ReferenceEquals(x, y)) return 0;
        if (x is null) return 1;                       // nulls last
        if (y is null) return -1;
        int result = y.Amount.CompareTo(x.Amount);     // y before x: largest first
        return result != 0 ? result : string.CompareOrdinal(x.Reader, y.Reader);
    }
}

sealed class ByShelfOrder : IComparer<Fine>
{
    public int Compare(Fine? x, Fine? y)
    {
        if (ReferenceEquals(x, y)) return 0;
        if (x is null) return -1;
        if (y is null) return 1;
        return (x.Item, x.Reader).CompareTo((y.Item, y.Reader));   // tuples compare element by element
    }
}
