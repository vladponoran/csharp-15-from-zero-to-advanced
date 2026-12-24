// Listing 16.2: what a derived object contains: private fields of the base, and one set of static fields
Book first = new Book("Dune", "978-0441172719");
Book second = new Book("Emma", "978-0141439587");
Item plain = new Item("Pamphlet");

first.RecordLoan();
first.RecordLoan();
second.RecordLoan();
Console.WriteLine($"loans recorded: {first.Title} {first.GetLoans()}, {second.Title} {second.GetLoans()}");

Console.WriteLine($"Item.Created: {Item.Created}, Book.Created: {Book.Created}");   // one field, two names
Console.WriteLine($"Book.Published: {Book.Published}");

long before = GC.GetAllocatedBytesForCurrentThread();
Item i = new Item("x");
long afterItem = GC.GetAllocatedBytesForCurrentThread();
Book b = new Book("y", "z");
long afterBook = GC.GetAllocatedBytesForCurrentThread();
Console.WriteLine($"an Item object: {afterItem - before} bytes, a Book object: {afterBook - afterItem} bytes");
GC.KeepAlive(i);
GC.KeepAlive(b);

class Item
{
    private int loans;                              // private: Book objects have it, Book code cannot touch it

    public Item(string title)
    {
        Title = title;
        Created++;
    }

    public static int Created { get; private set; }

    public string Title { get; }

    public void RecordLoan() => loans++;            // Book objects reach loans through Item's own methods
    public int GetLoans() => loans;
}

class Book : Item
{
    public Book(string title, string isbn) : base(title)
    {
        Isbn = isbn;
        Published++;
    }

    public static int Published { get; private set; }

    public string Isbn { get; }
}
