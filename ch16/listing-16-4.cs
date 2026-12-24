// Listing 16.4: what the compiler refuses when a derived class uses the members of its base
Item item = new Book("Dune", "Frank Herbert");
Console.WriteLine(item.Author);                     // CS1061: an Item variable sees only Item's members

class Item
{
    private int loans;

    public Item(string title) => Title = title;

    public string Title { get; }
    public int GetLoans() => loans;
}

class Book : Item
{
    public Book(string title, string author) : base(title) => Author = author;

    public string Author { get; }
    public int Title = 0;                           // CS0108 (warning): hides Item.Title

    public void Lend()
    {
        loans++;                                    // CS0122: private to Item
    }

    public static string Describe() => base.Title;  // CS1511: no base in a static method
}
