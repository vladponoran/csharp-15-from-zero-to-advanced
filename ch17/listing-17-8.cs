// Listing 17.8: A virtual call from a base constructor runs the derived override too early
Console.WriteLine("Creating a Book:");
Book book = new Book("Dune");
Console.WriteLine($"After construction: {book.Describe()}");

Console.WriteLine();
Console.WriteLine("Creating a Dvd:");
try
{
    Dvd dvd = new Dvd("Arrival");
}
catch (NullReferenceException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
    Console.WriteLine(e.StackTrace);
}

class Item
{
    protected Item()
    {
        Console.WriteLine($"  Item constructor calls Describe(): {Describe()}");
    }

    public virtual string Describe() => "an item";
}

class Book : Item
{
    private string kind = "book";      // field initializer: runs before Item's constructor
    private string title;              // assigned in the body: runs after Item's constructor

    public Book(string title)
    {
        this.title = title;
        Console.WriteLine($"  Book constructor body, title = {this.title}");
    }

    public override string Describe() => $"{kind}, title = {title ?? "<not set yet>"}";
}

class Dvd : Item
{
    private string title;

    public Dvd(string title) => this.title = title;

    // The compiler sees no problem: title is non-nullable and the constructor assigns it
    public override string Describe() => $"DVD, {title.Length} letters in the title";
}
