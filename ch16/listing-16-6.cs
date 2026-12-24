// Listing 16.6: the order of initialization in a hierarchy of three classes
Console.WriteLine("creating the first e-book");
Ebook first = new Ebook();
Console.WriteLine("creating the second e-book");
Ebook second = new Ebook();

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
    private static int itemShared = Trace.Say("Item: static field initializer");
    private int itemField = Trace.Say("Item: field initializer");

    static Item() => Trace.Say("Item: static constructor");

    public Item() => Trace.Say("Item: constructor body");
}

class Book : Item
{
    private static int bookShared = Trace.Say("Book: static field initializer");
    private int bookField = Trace.Say("Book: field initializer");

    static Book() => Trace.Say("Book: static constructor");

    public Book() => Trace.Say("Book: constructor body");
}

class Ebook : Book
{
    private static int ebookShared = Trace.Say("Ebook: static field initializer");
    private int ebookField = Trace.Say("Ebook: field initializer");

    static Ebook() => Trace.Say("Ebook: static constructor");

    public Ebook() => Trace.Say("Ebook: constructor body");
}
