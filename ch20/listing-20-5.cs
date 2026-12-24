// Listing 20.5: inheritance between records, interfaces and the EqualityContract
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Book paper = new Book { Title = "Emma", Year = 1815 };
Book digital = new Ebook { Title = "Emma", Year = 1815, SizeMb = 2.5 };
Ebook copy = new Ebook { Title = "Emma", Year = 1815, SizeMb = 2.5 };

Console.WriteLine(paper);
Console.WriteLine(digital);
Console.WriteLine($"paper == digital:          {paper == digital}");
Console.WriteLine($"digital == paper:          {digital == paper}");
Console.WriteLine($"paper.Equals(digital):     {paper.Equals(digital)}");
Console.WriteLine($"digital.Equals(paper):     {digital.Equals(paper)}");
Console.WriteLine($"digital == copy:           {digital == copy}");
Console.WriteLine($"contracts: {paper.Contract().Name}, {digital.Contract().Name}");

IPriced priced = new Ebook { Title = "Dune", Year = 1965, SizeMb = 1.2 };
Console.WriteLine($"price through the interface: {priced.Price}");
Console.WriteLine($"IEquatable<Book>: {paper is IEquatable<Book>}, IComparable: {paper is IComparable}");

Medium[] items = [new Disc("Abbey Road", 47), new Tape("Kind of Blue", 46), new Disc("Blue", 36)];
foreach (Medium item in items)
{
    string kind = item switch
    {
        Disc d => $"disc of {d.Minutes} min",
        Tape t => $"tape of {t.Minutes} min",
    };
    Console.WriteLine($"{item.Name}: {kind}");
}

record Book
{
    public string Title { get; init; } = "";
    public int Year { get; init; }

    public Type Contract() => EqualityContract;
}

interface IPriced
{
    decimal Price { get; }
}

record Ebook : Book, IPriced
{
    public double SizeMb { get; init; }
    public decimal Price => SizeMb < 1 ? 4.99m : 6.99m;
}

closed record Medium
{
    public string Name { get; init; } = "";
}

sealed record Disc : Medium
{
    public Disc(string name, int minutes)
    {
        Name = name;
        Minutes = minutes;
    }

    public int Minutes { get; }
}

sealed record Tape : Medium
{
    public Tape(string name, int minutes)
    {
        Name = name;
        Minutes = minutes;
    }

    public int Minutes { get; }
}
