// Listing 17.5: Virtual properties, overriding one accessor, and covariant return types
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Item item = new Item("Old map");
Book book = new Book("Dune");

item.LoanDays = 30;
book.LoanDays = 30;                  // Book overrides only get: the set of Item still runs
Console.WriteLine($"Item: {item.LoanDays} days, category {item.Category}");
Console.WriteLine($"Book: {book.LoanDays} days, category {book.Category}");

Item copyOfItem = item.Copy();       // static type Item
Book copyOfBook = book.Copy();       // static type Book: no cast needed
Item copyThroughItem = ((Item)book).Copy();
Console.WriteLine($"{copyOfItem.GetType().Name} {copyOfBook.GetType().Name} {copyThroughItem.GetType().Name}");
Console.WriteLine($"Copy of the book: {copyOfBook.Title}, {copyOfBook.LoanDays} days");

class Item
{
    private int loanDays = 14;

    public Item(string title) => Title = title;

    public string Title { get; }

    // A virtual property with both accessors
    public virtual int LoanDays
    {
        get => loanDays;
        set => loanDays = value > 0 ? value : throw new ArgumentOutOfRangeException(nameof(value));
    }

    // A virtual get-only auto-property
    public virtual string Category { get; } = "general";

    public virtual Item Copy()
    {
        Item copy = new Item(Title);
        copy.LoanDays = LoanDays;
        return copy;
    }
}

class Book : Item
{
    public Book(string title) : base(title) { }

    // Overrides only the get accessor; books are lent for at most 21 days
    public override int LoanDays
    {
        get => Math.Min(base.LoanDays, 21);
    }

    public override string Category => "books";

    // Covariant return type: the override returns a more derived type
    public override Book Copy()
    {
        Book copy = new Book(Title);
        copy.LoanDays = base.LoanDays;
        return copy;
    }
}
