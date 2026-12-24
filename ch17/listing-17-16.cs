// Listing 17.16: Static members are not virtual; a derived class can only hide them
Item.Create("Old map");
Book.Create("Dune");
Book.Create("Emma");

Console.WriteLine($"Item.Created = {Item.Created}, Book.Created = {Book.Created}");
Console.WriteLine($"Item.Prefix = {Item.Prefix}, Book.Prefix = {Book.Prefix}");

class Item
{
    public static int Created { get; protected set; }
    public static string Prefix => "I";

    public static Item Create(string title)
    {
        Created++;
        Console.WriteLine($"Item.Create({title}), prefix {Prefix}");
        return new Item();
    }
}

class Book : Item
{
    public new static int Created { get; private set; }       // a separate counter for books
    public new static string Prefix => "B";

    public new static Book Create(string title)
    {
        Created++;                                             // Book.Created
        Item.Create(title);                                    // also counts in Item.Created
        Console.WriteLine($"Book.Create({title}), prefix {Prefix}");
        return new Book();
    }
}
