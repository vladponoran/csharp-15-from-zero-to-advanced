// Listing 20.12: customizing the members of a positional record
Book a = new Book("  Dune  ", "Frank Herbert", 1965);
Console.WriteLine($"[{a.Title}] {a.Year}");
Book b = new Book("Emma");
Console.WriteLine(b);

Loan loan = new Loan("B-17", "Ana");
loan.Reader = "Ion";                              // redeclared with set
Console.WriteLine(loan);

Copy copy = new Copy("C-3", 2);
Console.WriteLine($"{copy}, shelf field: {copy.Shelf}");

Level level = new Level(-1);                      // the initializer does not call the init accessor
Console.WriteLine($"Level accepted {level.Value}");
try
{
    Level copied = level with { Value = -2 };     // with goes through the accessor
    Console.WriteLine(copied);
}
catch (ArgumentOutOfRangeException e)
{
    Console.WriteLine($"Level refused {e.ActualValue} in with");
}
foreach (int value in new int[] { -1, 5 })
{
    try
    {
        SafeLevel safe = new SafeLevel(value);
        Console.WriteLine($"SafeLevel accepted {safe.Value}");
        Console.WriteLine(safe with { Value = -3 });
    }
    catch (ArgumentOutOfRangeException e)
    {
        Console.WriteLine($"SafeLevel refused {e.ActualValue}");
    }
}

record Book(string Title, string Author, int Year)
{
    public string Title { get; init; } = Title.Trim();          // replaces the generated property

    public int Year { get; init; } = Year >= 1450 ? Year
        : throw new ArgumentOutOfRangeException(nameof(Year));

    public Book(string title) : this(title, "unknown", 2000)    // must call the primary constructor
    {
    }
}

record Loan(string ItemId, string Reader)
{
    public string Reader { get; set; } = Reader;                 // mutable, unlike the generated one
}

record Copy(string Id, int Shelf)
{
    public readonly int Shelf = Shelf;                          // a field instead of a property
}

record Level(int Value)
{
    public int Value
    {
        get;
        init => field = value >= 0 ? value : throw new ArgumentOutOfRangeException(nameof(Value), value, null);
    } = Value;
}

record SafeLevel(int Value)
{
    public int Value { get; init => field = Check(value); } = Check(Value);   // both paths checked

    private static int Check(int value)
    {
        return value >= 0 ? value : throw new ArgumentOutOfRangeException(nameof(Value), value, null);
    }
}
