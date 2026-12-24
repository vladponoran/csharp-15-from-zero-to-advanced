// Listing 16.35: the other members of an exception: Message as an override, StackTrace, Source, HResult
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

LateReturnException created = new LateReturnException("Dune", days: 3, feePerDay: 0.50m);
Console.WriteLine($"before throw: StackTrace is null: {created.StackTrace is null}, Source is null: {created.Source is null}");
Console.WriteLine($"Message: {created.Message}");

try
{
    Library.Return("Dune", daysLate: 3);
}
catch (LateReturnException e)
{
    Console.WriteLine($"Message: {e.Message}");
    Console.WriteLine($"after throw: StackTrace is null: {e.StackTrace is null}, Source: {e.Source}");
    Console.WriteLine($"HResult: 0x{e.HResult:X8}, of an ArgumentException: 0x{new ArgumentException().HResult:X8}");
}

class LateReturnException : Exception
{
    public LateReturnException(string title, int days, decimal feePerDay)
    {
        Title = title;
        Days = days;
        FeePerDay = feePerDay;
    }

    public string Title { get; }
    public int Days { get; }
    public decimal FeePerDay { get; }

    public override string Message =>               // computed on every read
        $"'{Title}' was returned {Days} day(s) late: {Days * FeePerDay:F2} EUR to pay.";
}

class Library
{
    public static void Return(string title, int daysLate)
    {
        if (daysLate > 0)
        {
            throw new LateReturnException(title, daysLate, 0.50m);
        }
    }
}
