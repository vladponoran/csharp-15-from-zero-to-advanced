// Listing 16.14: what protected does not allow
Item item = new Book("Dune");
item.Price = 10m;                                   // CS0122: protected, and this code is not in a derived class

class Item
{
    public Item(string title) => Title = title;

    public string Title { get; }
    protected decimal Price { get; set; }
}

class Book : Item
{
    public Book(string title) : base(title) { }

    public void CopyPriceFrom(Item other, Book book, Dvd dvd)
    {
        Price = book.Price;                         // fine: book is a Book
        Price = other.Price;                        // CS1540: other may be a Dvd
        Price = dvd.Price;                          // CS1540: a sibling's protected member
    }

    public object Duplicate(object source)
    {
        object copy = source.MemberwiseClone();     // CS1540: object.MemberwiseClone through object
        return MemberwiseClone();                   // fine: through this, a Book
    }
}

class Dvd : Item
{
    public Dvd(string title) : base(title) { }
}
