// Listing 16.21: the static type decides what the compiler allows; the run-time type is the object's
Item item = new Book("Dune");

Printer.Show(item);                                 // chosen by the compiler from the variable's type
Printer.Show(new Book("Emma"));
Printer.Show((Book)item);

Console.WriteLine($"GetType() == typeof(Item): {item.GetType() == typeof(Item)}, is Item: {item is Item}");
Console.WriteLine($"GetType() == typeof(Book): {item.GetType() == typeof(Book)}, is Book: {item is Book}");
Ebook ebook = new Ebook("Notes");
Console.WriteLine($"an Ebook: is Book: {ebook is Book}, GetType() == typeof(Book): {ebook.GetType() == typeof(Book)}");

Item[] shelf = new Book[2];                         // allowed: an array of Book is an array of Item
shelf[0] = new Book("Persuasion");
Console.WriteLine($"shelf is {shelf.GetType().Name}");
try
{
    shelf[1] = new Item("Map");                     // compiles, but the array holds only Book objects
}
catch (ArrayTypeMismatchException e)
{
    Console.WriteLine($"ArrayTypeMismatchException: {e.Message}");
}

class Printer
{
    public static void Show(Item item) => Console.WriteLine($"Show(Item) received a {item.GetType().Name}");
    public static void Show(Book book) => Console.WriteLine($"Show(Book) received a {book.GetType().Name}");
}

class Item
{
    public Item(string title) => Title = title;
    public string Title { get; }
}

class Book : Item
{
    public Book(string title) : base(title) { }
}

class Ebook : Book
{
    public Ebook(string title) : base(title) { }
}
