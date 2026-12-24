// Listing 32.1: First, Last and Single, and what each does when there is no item, or more than one
Book[] books =
[
    new("Dune", "Herbert", 1965, 412),
    new("Emma", "Austen", 1815, 474),
    new("The Dispossessed", "Le Guin", 1974, 387),
    new("Persuasion", "Austen", 1817, 249),
    new("Neuromancer", "Gibson", 1984, 271),
];
Book[] none = [];

// First and Last: the first or last item, or the first or last that satisfies a condition
Console.WriteLine($"First():               {books.First()}");
Console.WriteLine($"First(Austen):         {books.First(b => b.Author == "Austen")}");
Console.WriteLine($"Last(Austen):          {books.Last(b => b.Author == "Austen")}");

// Single: the only item, or the only one that satisfies a condition
Console.WriteLine($"Single(Gibson):        {books.Single(b => b.Author == "Gibson")}");

// When the sequence breaks the operator's promise, it throws InvalidOperationException
Try("First() on nothing", () => none.First());
Try("First(after 2000)", () => books.First(b => b.Year > 2000));
Try("Single(Austen)", () => books.Single(b => b.Author == "Austen"));
Try("Single() on five", () => books.Single());

// The OrDefault variants return a default value instead of throwing for "no item"...
Console.WriteLine($"FirstOrDefault(2000):  {books.FirstOrDefault(b => b.Year > 2000)?.ToString() ?? "null"}");
Console.WriteLine($"LastOrDefault(...):    {none.LastOrDefault(new Book("(none)", "", 0, 0))}");
Console.WriteLine($"SingleOrDefault(2000): {books.SingleOrDefault(b => b.Year > 2000)?.ToString() ?? "null"}");
// ...but SingleOrDefault still throws when there is more than one
Try("SingleOrDefault(Austen)", () => books.SingleOrDefault(b => b.Author == "Austen"));

// For a value type, the default is 0, which may be a real item
int[] years = [1965, 0, 1974];
Console.WriteLine($"first year before 1900: {years.FirstOrDefault(y => y < 1900)}");
Console.WriteLine($"first year after 2000:  {years.FirstOrDefault(y => y > 2000)}");
Console.WriteLine($"with a default of -1:   {years.FirstOrDefault(y => y > 2000, -1)}");

static void Try(string label, Func<Book?> query)
{
    try
    {
        Console.WriteLine($"{label}: {query()}");
    }
    catch (InvalidOperationException e)
    {
        Console.WriteLine($"{label}: {e.GetType().Name}: {e.Message}");
    }
}

record Book(string Title, string Author, int Year, int Pages)
{
    public override string ToString() => $"{Title} ({Year})";
}
