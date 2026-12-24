// Listing 20.2: what record equality compares
Publisher chilton = new Publisher { Name = "Chilton", City = "Philadelphia" };
Edition a = new Edition { Title = "Dune", Publisher = chilton, Printings = [1965, 1984] };
Edition b = new Edition
{
    Title = "Dune",
    Publisher = new Publisher { Name = "Chilton", City = "Philadelphia" },
    Printings = [1965, 1984],
};
Console.WriteLine($"equal titles and publishers, separate arrays: {a == b}");
Edition c = new Edition { Title = "Dune", Publisher = chilton, Printings = a.Printings };
Console.WriteLine($"the same array:                              {a == c}");

Rating nan1 = new Rating { Stars = double.NaN };
Rating nan2 = new Rating { Stars = double.NaN };
Console.WriteLine($"NaN ratings:     {nan1 == nan2}   (double ==: {nan1.Stars == nan2.Stars})");
Console.WriteLine($"0.0 and -0.0:    {new Rating { Stars = 0.0 } == new Rating { Stars = -0.0 }}");

Loan first = new Loan { ItemId = "B-1" };
Loan second = new Loan { ItemId = "B-1" };
second.Renew();                                // changes a private field
Console.WriteLine($"private field differs: {first == second}");
Console.WriteLine($"but ToString agrees:   {first} / {second}");

Shelf shelf = new Shelf { Code = "A1", Count = 10 };
int before = shelf.GetHashCode();
shelf.Count = 11;                              // a mutable record
Console.WriteLine($"hash code unchanged after a change: {before == shelf.GetHashCode()}");

record Publisher
{
    public string Name { get; init; } = "";
    public string City { get; init; } = "";
}

record Edition
{
    public string Title { get; init; } = "";
    public Publisher? Publisher { get; init; }
    public int[] Printings { get; init; } = [];
}

record Rating
{
    public double Stars { get; init; }
}

record Loan
{
    private int renewals;

    public string ItemId { get; init; } = "";

    public void Renew() => renewals++;
}

record Shelf
{
    public string Code { get; init; } = "";
    public int Count { get; set; }
}
