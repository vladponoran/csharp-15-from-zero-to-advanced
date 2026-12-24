// Listing 16.34: wrapping exceptions, and the messages of the three constructors
string[] lines = ["Dune;1965", "Emma;1815", "Ulysses;nineteen-22", "Beowulf"];

try
{
    CatalogImporter.Import(lines);
}
catch (CatalogImportException e)
{
    Console.WriteLine($"caught {e.GetType().Name} for line {e.LineNumber}");
    Exception? current = e;
    int depth = 0;
    while (current is not null)                     // walk the chain of inner exceptions
    {
        Console.WriteLine($"{new string(' ', depth * 2)}{current.GetType().Name}: {current.Message}");
        current = current.InnerException;
        depth++;
    }
    Console.WriteLine($"GetBaseException(): {e.GetBaseException().GetType().Name}");
}

Console.WriteLine();
Console.WriteLine($"no message:   {new CatalogException().Message}");
Console.WriteLine($"null message: {new CatalogException(null).Message}");
Console.WriteLine($"with inner:   {new CatalogException("outer", new TimeoutException()).InnerException?.GetType().Name}");

class CatalogException : Exception
{
    public CatalogException() { }
    public CatalogException(string? message) : base(message) { }
    public CatalogException(string? message, Exception? innerException) : base(message, innerException) { }
}

class CatalogImportException : CatalogException
{
    public CatalogImportException(int lineNumber, string line, Exception innerException)
        : base($"Line {lineNumber} ('{line}') could not be imported.", innerException)
    {
        LineNumber = lineNumber;
    }

    public int LineNumber { get; }
}

class CatalogImporter
{
    public static void Import(string[] lines)
    {
        for (int i = 0; i < lines.Length; i++)
        {
            try
            {
                ParseLine(lines[i]);
            }
            catch (FormatException e)               // low-level error, high-level meaning
            {
                throw new CatalogImportException(i + 1, lines[i], e);
            }
        }
    }

    private static void ParseLine(string line)
    {
        string[] parts = line.Split(';');
        try
        {
            int year = int.Parse(parts[1]);
            Console.WriteLine($"imported {parts[0]} ({year})");
        }
        catch (FormatException e)
        {
            throw new FormatException($"'{parts[1]}' is not a year.", e);   // add context, keep the cause
        }
    }
}
