// Exercise 13.4 (solution): predict the output
Cell a = new Cell(1);
Cell b = a;
Cell c = new Cell(1);
b.Value++;
Console.WriteLine($"1: {a.Value} {b.Value} {c.Value}");
Console.WriteLine($"2: {a == b} {a == c} {a.Value == c.Value + 1}");

Cell[] cells = [a, c, a];
cells[2].Value = 10;
Console.WriteLine($"3: {a.Value} {cells[0].Value} {cells[1].Value}");

Reset(a);
Replace(c);
Console.WriteLine($"4: {a.Value} {b.Value} {c.Value}");

Cell d = a.Twin();
d.Value = 7;
a = d;
Console.WriteLine($"5: {a.Value} {b.Value} {d == a}");

static void Reset(Cell cell)
{
    cell.Value = 0;
}

static void Replace(Cell cell)
{
    cell = new Cell(99);
    cell.Value++;
}

class Cell
{
    public int Value;

    public Cell(int value)
    {
        Value = value;
    }

    public Cell Twin() => new Cell(Value);
}
