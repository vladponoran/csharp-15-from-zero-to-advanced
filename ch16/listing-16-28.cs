// Listing 16.28: equality in a hierarchy: is breaks symmetry, GetType() keeps it
Item item = new Item("Dune", 1965);
Book book = new Book("Dune", 1965, "Frank Herbert");
Console.WriteLine($"with is:        item.Equals(book) {item.Equals(book)}, book.Equals(item) {book.Equals(item)}");

StrictItem strictItem = new StrictItem("Dune", 1965);
StrictBook strictBook = new StrictBook("Dune", 1965, "Frank Herbert");
StrictBook strictTwin = new StrictBook("Dune", 1965, "Frank Herbert");
Console.WriteLine($"with GetType(): item.Equals(book) {strictItem.Equals(strictBook)}, book.Equals(item) {strictBook.Equals(strictItem)}");
Console.WriteLine($"with GetType(): two equal books {strictBook.Equals(strictTwin)}");

class Item
{
    public Item(string title, int year)
    {
        Title = title;
        Year = year;
    }

    public string Title { get; }
    public int Year { get; }

    public override bool Equals(object? obj) =>
        obj is Item other && Title == other.Title && Year == other.Year;   // a Book is an Item too

    public override int GetHashCode() => HashCode.Combine(Title, Year);
}

class Book : Item
{
    public Book(string title, int year, string author) : base(title, year) => Author = author;

    public string Author { get; }

    public override bool Equals(object? obj) =>
        obj is Book other && Title == other.Title && Year == other.Year && Author == other.Author;

    public override int GetHashCode() => HashCode.Combine(Title, Year, Author);
}

class StrictItem
{
    public StrictItem(string title, int year)
    {
        Title = title;
        Year = year;
    }

    public string Title { get; }
    public int Year { get; }

    public override bool Equals(object? obj)
    {
        if (obj is null || obj.GetType() != GetType())   // exactly the same class, or not equal
        {
            return false;
        }
        StrictItem other = (StrictItem)obj;
        return Title == other.Title && Year == other.Year;
    }

    public override int GetHashCode() => HashCode.Combine(Title, Year);
}

class StrictBook : StrictItem
{
    public StrictBook(string title, int year, string author) : base(title, year) => Author = author;

    public string Author { get; }

    public override bool Equals(object? obj) =>
        base.Equals(obj) && Author == ((StrictBook)obj).Author;   // base checked the type and the base fields

    public override int GetHashCode() => HashCode.Combine(base.GetHashCode(), Author);
}
