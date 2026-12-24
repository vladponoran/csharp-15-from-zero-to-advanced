namespace Library;

// Turns what the desk reports into lines for the screen at the desk.
public static class Notices
{
    // Property patterns, extended ones included, on the arguments of an event.
    public static string Describe(DeskEventArgs e) => e switch
    {
        { Kind: DeskEventKind.Fine, Fine.Amount: >= 5m } => $"FINE!  {e.Message}: ask for payment now",
        { Kind: DeskEventKind.Fine } => $"fine   {e.Message}",
        { Kind: DeskEventKind.Reminder, Member: { Id: var id, Name: var name } } => $"remind #{id} {name} by phone",
        { Kind: DeskEventKind.Lent } => $"lent   {e.Message}",
        _ => e.Message,
    };

    // A result of the store: the patterns look inside the union, at the book or at the problem.
    public static string Describe<T>(Result<T> result) where T : notnull => result switch
    {
        Book { Title: var title, Year: var year } => $"added  {title} ({year})",
        Problem { Message: var message } => $"refused: {message}",
        T value => $"added  {value}",
        null => "no result",
    };
}
