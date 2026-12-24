// Exercise 14.2: an immutable book with required and init-only properties
Book dune = new Book { Title = "Dune", Author = "Frank Herbert", Year = 1965, Pages = 412 };
Book emma = new Book { Title = "Emma", Author = "Jane Austen", Pages = 474 };
Book revised = dune.WithTitle("Dune (revised)");

Console.WriteLine(dune.Describe());
Console.WriteLine(emma.Describe());
Console.WriteLine(revised.Describe());

try
{
    Book future = new Book { Title = "Tomorrow", Author = "Nobody", Year = 2150, Pages = 10 };
}
catch (ArgumentOutOfRangeException e)
{
    Console.WriteLine($"refused: {e.ParamName} = {e.ActualValue}");
}

class Book
{
    public required string Title
    {
        get;
        init
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value);
            field = value.Trim();
        }
    }

    public required string Author { get; init; }

    public int? Year
    {
        get;
        init
        {
            if (value is not null)
            {
                ArgumentOutOfRangeException.ThrowIfLessThan(value.Value, 1450);
                ArgumentOutOfRangeException.ThrowIfGreaterThan(value.Value, 2026);
            }
            field = value;
        }
    }

    public int Pages
    {
        get;
        init
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
            field = value;
        }
    } = 1;

    public Book WithTitle(string title) =>
        new Book { Title = title, Author = Author, Year = Year, Pages = Pages };

    public string Describe() => $"{Title} by {Author} ({Year?.ToString() ?? "year unknown"}), {Pages} pages";
}
