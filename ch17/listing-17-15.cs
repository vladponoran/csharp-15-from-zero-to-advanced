// Listing 17.15: A base class gains a virtual method that a derived class already has
Item item = new Book("Dune");
item.Close();
Console.WriteLine();
((Book)item).Archive();

// Version 2 of a library class: Close() now calls a new virtual method Archive()
class Item
{
    public Item(string title) => Title = title;

    public string Title { get; }

    public void Close()
    {
        Console.WriteLine($"Closing {Title}");
        Archive();
    }

    public virtual void Archive() => Console.WriteLine("  Item.Archive: moved to the archive database");
}

// Written against version 1, which had no Archive method
class Book : Item
{
    public Book(string title) : base(title) { }

    public void Archive() => Console.WriteLine("  Book.Archive: sent to the storage room, catalog updated");
}
