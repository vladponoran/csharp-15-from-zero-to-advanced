// Listing 16.7: an exception in the base constructor
Book? book = null;
try
{
    book = new Book("", "Frank Herbert");
}
catch (ArgumentException e)
{
    Console.WriteLine($"caught {e.GetType().Name} for parameter '{e.ParamName}'");
}
Console.WriteLine($"book is null: {book is null}, books created: {Book.Created}");

class Trace
{
    public static int Say(string message)
    {
        Console.WriteLine($"  {message}");
        return 0;
    }
}

class Item
{
    private int itemField = Trace.Say("Item: field initializer");

    public Item(string title)
    {
        Trace.Say("Item: constructor body starts");
        ArgumentException.ThrowIfNullOrEmpty(title);
        Title = title;
        Trace.Say("Item: constructor body ends");
    }

    public string Title { get; }
}

class Book : Item
{
    private int bookField = Trace.Say("Book: field initializer");

    public Book(string title, string author) : base(title)
    {
        Trace.Say("Book: constructor body");
        Author = author;
        Created++;
    }

    public static int Created { get; private set; }
    public string Author { get; }
}
