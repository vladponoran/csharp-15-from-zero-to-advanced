// Listing 17.4: Default values and parameter names in overrides come from the static type
Book book = new Book();
Item item = book;

book.Print();                 // Book.Print runs with Book's default: 5
item.Print();                 // Book.Print runs with Item's default: 1
book.Print(copies: 2);        // through Book, the parameter is called copies
item.Print(count: 3);         // through Item, it is called count

class Item
{
    public virtual void Print(int count = 1) => Console.WriteLine($"Item.Print({count})");
}

class Book : Item
{
    // Same parameter type, different name and different default value: legal, and confusing
    public override void Print(int copies = 5) => Console.WriteLine($"Book.Print({copies})");
}
