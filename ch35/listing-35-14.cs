// Listing 35.14: decisions on two hierarchies: a tuple pattern, and double dispatch with virtual methods
Reader[] readers = [new Student("Ana"), new Adult("Ion"), new Senior("Maria")];
Item[] items = [new Book("Dune"), new Dvd("Alien")];
foreach (Reader reader in readers)
{
    foreach (Item item in items)
    {
        Console.WriteLine($"{reader.Name,-6} {item.Title,-6} pattern: {Days(reader, item),2}  dispatch: {item.DaysFor(reader),2}");
    }
}

// With patterns: the whole table in one place, every combination checked by the compiler
static int Days(Reader reader, Item item) => (reader, item) switch
{
    (Student, Book) => 28,
    (Senior, Book) => 35,
    (Adult, Book) => 21,
    (Student or Adult, Dvd) => 7,
    (Senior, Dvd) => 14,
};

// With virtual methods: the first call chooses the item, the second the reader
closed record Item(string Title)
{
    public abstract int DaysFor(Reader reader);
}
sealed record Book(string Title) : Item(Title)
{
    public override int DaysFor(Reader reader) => reader.DaysForBook();
}
sealed record Dvd(string Title) : Item(Title)
{
    public override int DaysFor(Reader reader) => reader.DaysForDvd();
}

closed record Reader(string Name)
{
    public abstract int DaysForBook();
    public abstract int DaysForDvd();
}
sealed record Student(string Name) : Reader(Name)
{
    public override int DaysForBook() => 28;
    public override int DaysForDvd() => 7;
}
sealed record Adult(string Name) : Reader(Name)
{
    public override int DaysForBook() => 21;
    public override int DaysForDvd() => 7;
}
sealed record Senior(string Name) : Reader(Name)
{
    public override int DaysForBook() => 35;
    public override int DaysForDvd() => 14;
}
