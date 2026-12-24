// Listing 18.5: nullability in implementations: what may differ from the interface
ILendable item = new Book("Dune");
item.Note("fragile cover");
Console.WriteLine($"{item.Name}, borrower: {item.Borrower}, code: {item.Code?.Length ?? 0} characters");
try
{
    item.Lend(null);                            // the interface allows null, Book.Lend does not expect it
}
catch (NullReferenceException e)                // only to show the failure: never catch this in real code
{
    Console.WriteLine($"Lend(null): {e.GetType().Name}");
}

interface ILendable
{
    string Name { get; }                        // never null
    string? Borrower { get; }                   // may be null
    string Code { get; }
    void Lend(string? borrower);                // accepts null
    void Note(string text);                     // does not accept null
}

class Book(string title) : ILendable
{
    private string notes = "";

    public string Name => title;
    public string Borrower => "nobody";         // safer than promised: never null
    public string? Code => null;                // less safe than promised: warning
    public void Lend(string borrower) =>        // accepts less than promised: warning
        Console.WriteLine($"lending to {borrower.Length} characters");
    public void Note(string? text) => notes += text ?? "(empty note)";   // accepts more: fine
}
