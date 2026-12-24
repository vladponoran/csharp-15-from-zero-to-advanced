// Listing 16.33: a hierarchy of custom exceptions, with data and filters
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

LoanDesk desk = new LoanDesk();
string[] requests = ["Dune/Ana", "Emma/Ana", "Ulysses/Ana", "Dune/Bogdan", "Beowulf/Carmen", "/Dan",
                     "Hamlet/Eva", "Odyssey/Eva", "Persuasion/Eva", "Ulysses/Eva"];

foreach (string request in requests)
{
    try
    {
        desk.Lend(request);
        Console.WriteLine($"{request,-15} lent");
    }
    catch (LimitReachedException e) when (e.Limit < 3)              // a filter on the exception's data
    {
        Console.WriteLine($"{request,-15} refused, small limit {e.Limit}: {e.Message}");
    }
    catch (ItemNotAvailableException e)
    {
        Console.WriteLine($"{request,-15} refused, {e.Title} is back on {e.DueBack:yyyy-MM-dd}");
    }
    catch (LibraryException e)                                       // any other library error
    {
        Console.WriteLine($"{request,-15} refused ({e.GetType().Name}): {e.Message}");
    }
    catch (ArgumentException e)                                      // InvalidRequestException derives from it
    {
        Console.WriteLine($"{request,-15} invalid ({e.GetType().Name}): {e.Message}");
    }
}

class LibraryException : Exception
{
    public LibraryException() { }
    public LibraryException(string? message) : base(message) { }
    public LibraryException(string? message, Exception? innerException) : base(message, innerException) { }
}

class ItemNotAvailableException : LibraryException
{
    public ItemNotAvailableException(string title, DateTime dueBack)
        : base($"'{title}' is on loan until {dueBack:yyyy-MM-dd}.")
    {
        Title = title;
        DueBack = dueBack;
    }

    public string Title { get; }
    public DateTime DueBack { get; }
}

class LimitReachedException : LibraryException
{
    public LimitReachedException(string member, int limit)
        : base($"{member} already has {limit} loan(s).")
    {
        Member = member;
        Limit = limit;
    }

    public string Member { get; }
    public int Limit { get; }
}

class InvalidRequestException : ArgumentException   // a .NET exception as the base
{
    public InvalidRequestException(string message, string paramName) : base(message, paramName) { }
}

class LoanDesk
{
    private readonly string[] lent = new string[10];
    private readonly string[] borrowers = new string[10];
    private int count;

    public void Lend(string request)
    {
        string[] parts = request.Split('/');
        if (parts.Length != 2 || parts[0].Length == 0)
        {
            throw new InvalidRequestException($"'{request}' is not in the form title/member.", nameof(request));
        }
        string title = parts[0];
        string member = parts[1];
        if (member == "Carmen")
        {
            throw new LibraryException("Carmen's card has expired.");
        }
        if (Array.IndexOf(lent, title, 0, count) >= 0)
        {
            throw new ItemNotAvailableException(title, new DateTime(2026, 12, 29));
        }
        int limit = member == "Eva" ? 3 : 2;       // Eva has a larger limit
        if (CountLoans(member) >= limit)
        {
            throw new LimitReachedException(member, limit);
        }
        lent[count] = title;
        borrowers[count] = member;
        count++;
    }

    private int CountLoans(string member)
    {
        int loans = 0;
        for (int i = 0; i < count; i++)
        {
            if (borrowers[i] == member)
            {
                loans++;
            }
        }
        return loans;
    }
}
