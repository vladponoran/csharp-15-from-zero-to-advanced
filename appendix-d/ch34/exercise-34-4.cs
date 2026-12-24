// Exercise 34.4: an immutable linked list processed with positional patterns
Cell? list = From(3, 1, 4, 1, 5, 9, 2, 6);
Cell? sorted = From(1, 2, 2, 5, 8);

Console.WriteLine($"list:      {Show(list)}");
Console.WriteLine($"length {Length(list)}, sum {Sum(list)}, last {Last(list)}, max {Max(list)}");
Console.WriteLine($"reversed:  {Show(Reverse(list))}");
Console.WriteLine($"first 3:   {Show(Take(list, 3))}, first 0: {Show(Take(list, 0))}, first 20: {Show(Take(list, 20))}");
Console.WriteLine($"pairs:     {Show(PairSums(list))}");
Console.WriteLine($"sorted? {IsSorted(list)} / {IsSorted(sorted)} / {IsSorted(null)} / {IsSorted(From(7))}");
Console.WriteLine($"without duplicates in a row: {Show(Compress(From(1, 1, 2, 2, 2, 3, 1, 1)))}");
Console.WriteLine($"empty: length {Length(null)}, last {Last(null)?.ToString() ?? "none"}, shown as {Show(null)}");

static Cell? From(params int[] values) => values.Reverse().Aggregate((Cell?)null, (tail, head) => new Cell(head, tail));

static int Length(Cell? cell) => cell switch
{
    null => 0,
    (_, var tail) => 1 + Length(tail),
};

static int Sum(Cell? cell) => cell switch
{
    null => 0,
    (var head, var tail) => head + Sum(tail),
};

static int? Last(Cell? cell) => cell switch
{
    null => null,
    (var head, null) => head,
    (_, var tail) => Last(tail),
};

static int? Max(Cell? cell) => cell switch
{
    null => null,
    (var head, null) => head,
    (var head, var tail) => Math.Max(head, Max(tail)!.Value),
};

static Cell? Reverse(Cell? cell, Cell? done = null) => cell switch
{
    null => done,
    (var head, var tail) => Reverse(tail, new Cell(head, done)),
};

static Cell? Take(Cell? cell, int count) => (cell, count) switch
{
    (null, _) or (_, <= 0) => null,
    ((var head, var tail), _) => new Cell(head, Take(tail, count - 1)),
};

// Two levels at once: the head and the head of the tail
static Cell? PairSums(Cell? cell) => cell switch
{
    (var a, (var b, var rest)) => new Cell(a + b, PairSums(rest)),
    _ => null,                                                    // nothing, or a single value left over
};

static bool IsSorted(Cell? cell) => cell switch
{
    null or (_, null) => true,
    (var a, (var b, _) tail) => a <= b && IsSorted(tail),
};

static Cell? Compress(Cell? cell) => cell switch
{
    (var a, (var b, _) tail) when a == b => Compress(tail),
    (var a, var tail) => new Cell(a, Compress(tail)),
    null => null,
};

static string Show(Cell? cell) => cell switch
{
    null => "()",
    _ => $"({string.Join(" ", Values(cell))})",
};

static IEnumerable<int> Values(Cell? cell)
{
    while (cell is (var head, var tail))
    {
        yield return head;
        cell = tail;
    }
}

record Cell(int Head, Cell? Tail);
