// Listing 17.2: Overrides on three levels, base calls, sealed override, and overloads
Item[] items = [new Item("Old map"), new Book("Dune", "Frank Herbert"), new RareBook("Hamlet", "W. Shakespeare", 1603)];

Console.WriteLine("Through Item variables:");
foreach (Item item in items)
{
    Console.WriteLine($"  {item.Describe()}");
}

Console.WriteLine("Which Show overload? The compiler decides; Describe is decided at run time:");
Item asItem = items[2];
RareBook asRare = (RareBook)items[2];
Printer.Show(asItem);
Printer.Show(asRare);
Printer.Show((Book)asItem);

class Item
{
    public Item(string title) => Title = title;

    public string Title { get; }

    public virtual string Describe() => $"\"{Title}\"";
}

class Book : Item
{
    public Book(string title, string author) : base(title) => Author = author;

    public string Author { get; }

    public override string Describe() => $"{base.Describe()} by {Author}";
}

class RareBook : Book
{
    public RareBook(string title, string author, int year) : base(title, author) => Year = year;

    public int Year { get; }

    // sealed: classes derived from RareBook cannot override Describe again
    public sealed override string Describe() => $"{base.Describe()}, printed in {Year}";
}

class Printer
{
    public static void Show(Item item) => Console.WriteLine($"  Show(Item):     {item.Describe()}");
    public static void Show(Book book) => Console.WriteLine($"  Show(Book):     {book.Describe()}");
}
