// Listing 16.19: upcasts, downcasts, as, is, and a declaration pattern
Item[] items = [new Book("Dune", "Frank Herbert"), new Dvd("Arrival", 116), new Item("Old map")];

Item first = items[0];                              // already stored as Item: an implicit upcast happened
Book book = (Book)first;                            // explicit downcast: checked when the program runs
Console.WriteLine($"cast: {book.Author}");

try
{
    Book wrong = (Book)items[1];                    // the object is a Dvd
}
catch (InvalidCastException e)
{
    Console.WriteLine($"InvalidCastException: {e.Message}");
}

foreach (Item item in items)
{
    Book? asBook = item as Book;                    // null instead of an exception
    Console.WriteLine($"{item.Title,-8} is Book: {item is Book,-5} | is Item: {item is Item,-5} | as Book: {(asBook is null ? "null" : asBook.Author)}");
}

foreach (Item item in items)
{
    if (item is Book b)                             // test and convert in one step
    {
        Console.WriteLine($"{b.Title}: a book by {b.Author}");
    }
    else if (item is Dvd d && d.Minutes > 90)
    {
        Console.WriteLine($"{d.Title}: a long film, {d.Minutes} min");
    }
    else if (item is not Dvd)
    {
        Console.WriteLine($"{item.Title}: neither a book nor a DVD, its type is {item.GetType().Name}");
    }
}

Item? missing = null;
Book? stillMissing = (Book?)missing;                // casting null always succeeds
Console.WriteLine($"cast of null: {stillMissing is null}, null is Item: {missing is Item}, null as Book: {(missing as Book) is null}");

class Item
{
    public Item(string title) => Title = title;
    public string Title { get; }
}

class Book : Item
{
    public Book(string title, string author) : base(title) => Author = author;
    public string Author { get; }
}

class Dvd : Item
{
    public Dvd(string title, int minutes) : base(title) => Minutes = minutes;
    public int Minutes { get; }
}
