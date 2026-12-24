// Listing 15.29: Catalog/Book.cs, a class with a factory method and a static counter
namespace Lending.Catalog;

public class Book
{
    private static int lastId;

    private Book(int id, string title)
    {
        Id = id;
        Title = title;
    }

    public int Id { get; }
    public string Title { get; }
    public bool IsOnLoan { get; internal set; }    // only code in this project may change it

    public static Book Register(string title)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        lastId++;
        return new Book(lastId, title.Trim());
    }
}
