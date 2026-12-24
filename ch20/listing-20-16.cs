// Listing 20.16: record structs, mutable and readonly
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Cell cell = new Cell(2, 3);
cell.Row = 5;                                     // positional properties have set
Console.WriteLine(cell);
Cell moved = cell with { Column = 9 };
Console.WriteLine($"{cell} / {moved}");

Cell copy = cell;                                 // a struct: assignment copies
copy.Row = 100;
Console.WriteLine($"cell.Row = {cell.Row}, copy.Row = {copy.Row}, equal: {cell == copy}");

Money price = new Money(12.50m, "EUR");
Money discounted = price with { Amount = price.Amount * 0.8m };
Console.WriteLine($"{price} -> {discounted}");
Console.WriteLine($"equal: {price == new Money(12.50m, "EUR")}, 12.5 vs 12.50: {new Money(12.5m, "EUR") == price}");

Console.WriteLine($"default: {default(Money)}, new(): {new Cell()}");
Console.WriteLine($"Range: {new Range(1, 4)}, Length {new Range(1, 4).Length}");

// value equality without boxing: the record struct implements IEquatable<T>
PlainCell p1 = new PlainCell { Row = 1, Column = 2 };
PlainCell p2 = p1;
Cell c1 = new Cell(1, 2);
Cell c2 = c1;
bool same = true;
long before = GC.GetAllocatedBytesForCurrentThread();
for (int i = 0; i < 1000; i++)
{
    same &= p1.Equals(p2);
}
long plainBytes = GC.GetAllocatedBytesForCurrentThread() - before;
before = GC.GetAllocatedBytesForCurrentThread();
for (int i = 0; i < 1000; i++)
{
    same &= c1.Equals(c2);
}
long recordBytes = GC.GetAllocatedBytesForCurrentThread() - before;
Console.WriteLine($"1000 Equals calls: plain struct {plainBytes} bytes, record struct {recordBytes} bytes ({same})");

record struct Cell(int Row, int Column);

readonly record struct Money(decimal Amount, string Currency)
{
    public override string ToString() => $"{Amount:0.00} {Currency}";
}

readonly record struct Range(int Start, int End)
{
    public int Length => End - Start;
}

struct PlainCell
{
    public int Row;
    public int Column;
}
