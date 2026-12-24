using System.Globalization;

namespace Library;

// What the librarian types at the desk, as a closed hierarchy: one record per command, with its own explanation.
public closed record Command;

[Usage("lend <isbn> to <member number>", "gives a book to a member, or puts the member in the line")]
public sealed record LendCommand(string Isbn, int MemberId) : Command;

[Usage("return <isbn>", "takes a book back")]
public sealed record ReturnCommand(string Isbn) : Command;

[Usage("waiting <isbn>", "shows who is waiting for a book")]
public sealed record WaitingCommand(string Isbn) : Command;

[Usage("overdue", "shows the loans that are late, and reminds the members")]
public sealed record OverdueCommand : Command;

[Usage("history [<count>]", "shows what has happened last")]
public sealed record HistoryCommand(int Count) : Command;

[Usage("date <yyyy-mm-dd>", "sets the day of the desk")]
public sealed record DateCommand(DateOnly Date) : Command;

[Usage("help", "shows this list")]
public sealed record HelpCommand : Command;

public static class Commands
{
    // The words of a line, matched with list patterns: each arm is the shape of one command.
    // A line that is not a command becomes a Problem, the other case of the union.
    public static Result<Command> Parse(string line) => line.Split(' ', StringSplitOptions.RemoveEmptyEntries) switch
    {
        ["lend", var isbn, "to", var id] when int.TryParse(id, out int memberId) => new LendCommand(isbn, memberId),
        ["lend", _, "to", var id] => new Problem($"'{id}' is not a member number"),

        ["return", var isbn] => new ReturnCommand(isbn),
        ["waiting", var isbn] => new WaitingCommand(isbn),
        ["overdue"] => new OverdueCommand(),
        ["history"] => new HistoryCommand(3),
        ["history", var count] when int.TryParse(count, out int n) && n > 0 => new HistoryCommand(n),
        ["date", var text] when DateOnly.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly date)
            => new DateCommand(date),
        ["help"] => new HelpCommand(),
        [var verb, ..] when Help.FormOf(verb) is string form => new Problem($"write: {form}"),
        [var verb, .. var arguments] => new Problem($"cannot understand '{verb}' with {arguments.Length} argument(s)"),
        [] => new Problem("the line is empty"),
    };
}

// Runs commands against a desk: the parser decides what was asked, an exhaustive switch does it.
public sealed class DeskConsole(LendingDesk desk, IReadOnlyDictionary<int, Member> members, DateOnly today)
{
    public DateOnly Today { get; private set; } = today;

    public string Run(string line) => Commands.Parse(line) switch
    {
        Command command => Execute(command),
        Problem(var message) => $"? {message}",
        null => "? no command",
    };

    // No discard: a new kind of command is a warning here until it is handled.
    private string Execute(Command command) => command switch
    {
        LendCommand(var isbn, var id) => members.GetValueOrDefault(id) switch
        {
            Member member => desk.Lend(isbn, member, Today),
            null => $"no member #{id}",
        },
        ReturnCommand(var isbn) => desk.Return(isbn, Today),
        WaitingCommand(var isbn) => desk.Waiting(isbn) switch
        {
            [] => "nobody is waiting",
            [var only] => $"{only.Name} is waiting",
            [var next, .. var others] => $"{next.Name} is next, then {string.Join(", ", others.Select(m => m.Name))}",
        },
        OverdueCommand => desk.Overdue(Today) switch
        {
            [] => "nothing is overdue",
            [var only] => $"overdue: {only}",
            [var first, .. var others] => $"overdue: {first}, and {others.Length} more",
        },
        HistoryCommand(var count) => desk.History.Take(count).ToArray() switch
        {
            [] => "nothing has happened yet",
            [var last] => $"last: {last}",
            [var last, .. var earlier] => $"last: {last}; before: {string.Join("; ", earlier)}",
        },
        DateCommand(var date) => SetDate(date),
        HelpCommand => string.Join('\n', Help.Lines()),
    };

    private string SetDate(DateOnly date)
    {
        Today = date;
        return $"today is {date:yyyy-MM-dd}";
    }
}
