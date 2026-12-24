// Listing 16.13: protected setters and init accessors used by derived classes
Book book = new Book("Dune", copies: 3);
Console.WriteLine(book.Describe());
book.Lend();
book.Lend();
Console.WriteLine(book.Describe());
// book.Available = 10;                             // CS0272: the setter is protected
// book.Shelf = "Z-9";                              // CS8852 outside an initializer; CS0272 in one: init is protected

Magazine magazine = new Magazine("Wired") { Issue = 12 };   // a public init of Item, set in an initializer
Console.WriteLine(magazine.Describe());

class Item
{
    protected Item(string title) => Title = title;

    public string Title { get; }
    public int Available { get; protected set; }    // anyone reads, the hierarchy writes
    public string Shelf { get; protected init; } = "unsorted";   // set only while an object is built
    public int Issue { get; init; }

    public string Describe() => $"{Title}: {Available} available, shelf {Shelf}, issue {Issue}";
}

class Book : Item
{
    public Book(string title, int copies) : base(title)
    {
        Available = copies;                         // protected set, in a constructor
        Shelf = "B-" + title.Length;                // protected init, in a constructor of a derived class
    }

    public void Lend()
    {
        if (Available > 0)
        {
            Available--;                            // protected set, in an ordinary method
        }
    }
}

class Magazine : Item
{
    public Magazine(string title) : base(title) => Shelf = "periodicals";
}
