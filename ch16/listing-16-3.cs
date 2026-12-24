// Listing 16.3: methods with the same name on two levels, and base.
Book book = new Book("Dune");

book.Add(5);                                        // Book.Add(double) wins, although Item.Add(int) fits exactly
book.Add("a note");                                 // only Item has an Add that accepts a string
Item sameObject = book;
sameObject.Add(5);                                  // through an Item variable, only Item's methods are candidates
book.AddInsideBook();

class Item
{
    public Item(string title) => Title = title;

    public string Title { get; }

    public void Add(int copies) => Console.WriteLine($"Item.Add(int): {copies} copies of {Title}");
    public void Add(string note) => Console.WriteLine($"Item.Add(string): note \"{note}\"");
}

class Book : Item
{
    public Book(string title) : base(title) { }

    public void Add(double weightKg) => Console.WriteLine($"Book.Add(double): {weightKg} kg of paper");

    public void AddInsideBook()
    {
        Add(5);                                     // the same rule inside the class: Book.Add(double)
        base.Add(5);                                // base.: look only in Item and above
        Console.WriteLine($"base.Title: {base.Title}, Title: {Title}");
    }
}
