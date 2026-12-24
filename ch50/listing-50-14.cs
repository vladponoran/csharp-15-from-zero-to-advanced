// Listing 50.14: three lifetimes, and who closes what
using var catalog = new Catalog();                                 // one for the whole program
foreach (string reader in (string[])["Ana", "Ion"])
{
    using var visit = new Visit(reader, catalog);                  // one for each visit
    visit.Ask("Dune");
    visit.Ask("Emma");
}

public sealed class Catalog : IDisposable
{
    public Catalog() => Console.WriteLine("catalog opened");
    public bool Has(string title) => title == "Dune";
    public void Dispose() => Console.WriteLine("catalog closed");
}

public sealed class Visit : IDisposable
{
    private readonly string reader;
    private readonly Catalog catalog;                              // borrowed: somebody else closes it
    private readonly StringWriter notes = new();                   // our own: we close it

    public Visit(string reader, Catalog catalog)
    {
        (this.reader, this.catalog) = (reader, catalog);
        Console.WriteLine($"  visit of {reader} begins");
    }

    public void Ask(string title)
    {
        var question = new Question(title);                        // one for each question: plain data, created on the spot
        notes.Write($"{question.Title}: {(catalog.Has(question.Title) ? "yes" : "no")}; ");
    }

    public void Dispose()
    {
        Console.WriteLine($"  visit of {reader} ends, {notes}");
        notes.Dispose();
    }
}

public sealed record Question(string Title);
