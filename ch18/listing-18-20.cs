// Listing 18.20: static members of an interface: constants, fields, a static constructor, factory methods
Console.WriteLine("start");
Console.WriteLine($"maximum loan: {ILendable.MaxLoanDays} days");      // a constant: no initialization needed
ILendable first = ILendable.Create("book", "Dune");                    // runs the static constructor first
ILendable second = ILendable.Create("laptop", "LT-07");
Console.WriteLine($"{first.Name}, {second.Name}; created: {ILendable.Created}");
Console.WriteLine(ILendable.Kinds.Length);

try
{
    ILendable.Create("boat", "Nautilus");
}
catch (ArgumentException e)
{
    Console.WriteLine(e.Message);
}

interface ILendable
{
    const int MaxLoanDays = 30;                              // constants are implicitly static
    static readonly string[] Kinds;                          // a static field: allowed, unlike instance fields
    static int Created { get; private set; }                 // a static auto-property, with its own field

    static ILendable()
    {
        Console.WriteLine("ILendable's static constructor");
        Kinds = ["book", "laptop"];
    }

    static ILendable Create(string kind, string name)        // a factory: callers need not know the classes
    {
        ILendable item = kind switch
        {
            "book" => new Book(name),
            "laptop" => new Laptop(name),
            _ => throw new ArgumentException($"Unknown kind '{kind}'. Known: {string.Join(", ", Kinds)}.", nameof(kind)),
        };
        Created++;
        return item;
    }

    string Name { get; }
}

class Book(string title) : ILendable
{
    public string Name => title;
}

class Laptop(string tag) : ILendable
{
    public string Name => $"laptop {tag}";
}
