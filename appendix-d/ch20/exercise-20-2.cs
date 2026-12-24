// Exercise 20.2: validation in init accessors, which with expressions cannot bypass
Book emma = new Book("Emma", "Jane Austen", 1815);
Book reprint = emma with { Year = 2003 };
Book trimmed = emma with { Title = "  Emma  " };
Console.WriteLine($"{reprint}  |  [{trimmed.Title}]");

try
{
    Book blank = emma with { Title = "   " };
    Console.WriteLine(blank);
}
catch (ArgumentException e)
{
    Console.WriteLine($"refused: {e.Message}");
}

try
{
    Book future = emma with { Year = 3000 };
    Console.WriteLine(future);
}
catch (ArgumentOutOfRangeException e)
{
    Console.WriteLine($"refused: {e.ParamName} = {e.ActualValue}");
}

try
{
    Book early = new Book("Codex", "unknown", 1200);
    Console.WriteLine(early);
}
catch (ArgumentOutOfRangeException e)
{
    Console.WriteLine($"refused in the constructor too: {e.ParamName} = {e.ActualValue}");
}

Console.WriteLine($"copies made: {Book.Copies}");

record Book(string Title, string Author, int Year)
{
    public static int Copies;

    protected Book(Book original)
    {
        Title = original.Title;
        Author = original.Author;
        Year = original.Year;
        Copies++;
    }

    public string Title { get; init => field = CheckTitle(value); } = CheckTitle(Title);

    public int Year { get; init => field = CheckYear(value); } = CheckYear(Year);

    private static string CheckTitle(string title)
    {
        return string.IsNullOrWhiteSpace(title)
            ? throw new ArgumentException("A title is required.", nameof(Title))
            : title.Trim();
    }

    private static int CheckYear(int year)
    {
        return year >= 1450 && year <= DateTime.Now.Year
            ? year
            : throw new ArgumentOutOfRangeException(nameof(Year), year, "The year is outside 1450 and the current year.");
    }
}
