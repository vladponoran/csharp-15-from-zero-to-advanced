using System.Collections.Frozen;
using System.Collections.Immutable;
using System.Text.RegularExpressions;

namespace Library;

// A desk whose loans survive the end of the program. The books come from the catalog file, and the loans are not stored at all:
// they are the result of all the commands in the journal, carried out again when the desk is opened.
public sealed partial class SavedDesk : IDisposable
{
    private readonly KeyedStore<string, Book> books = new();
    private readonly FrozenDictionary<int, Member> members;                   // by number: every line of the journal looks for one
    private readonly DeskConsole console;
    private readonly Shorthand shorthand;
    private readonly Journal journal;
    private readonly LibraryClock clock;

    private SavedDesk(string folder, ImmutableArray<Book> catalog, ImmutableArray<Member> members, Func<int, Money> finePolicy, LibraryClock clock, OpeningHours hours)
    {
        this.members = members.ToFrozenDictionary(member => member.Id);
        this.clock = clock;
        foreach (Book book in catalog)
        {
            books.Add(book);
        }
        Desk = new LendingDesk(books, [], finePolicy, hours.OnOrAfter);
        console = new DeskConsole(Desk, this.members, DateOnly.MinValue);
        shorthand = new Shorthand(books, members);
        journal = new Journal(Path.Combine(folder, "journal.txt"));
        var skipped = ImmutableArray.CreateBuilder<string>();
        foreach (string line in journal.Earlier.Select(entry => entry.Command))
        {
            if (Commands.Parse(line) is not Command command || !MayChange(command))
            {
                skipped.Add(line);                                            // it was written, so the book or the member was known then
                continue;
            }
            try
            {
                console.Run(line);                                            // the answers have been given long ago
            }
            catch (Exception)
            {
                // It failed in the same way the first time, and the desk went on.
            }
        }
        Skipped = skipped.ToImmutable();
    }

    public LendingDesk Desk { get; }

    public ImmutableArray<JournalEntry> Earlier => journal.Earlier;

    // Commands that no longer make sense, because a book or a member has disappeared since.
    public ImmutableArray<string> Skipped { get; }

    public static async Task<Result<SavedDesk>> OpenAsync(
        string folder, ImmutableArray<Member> members, Func<int, Money> finePolicy, LibraryClock clock, OpeningHours hours)
    {
        Result<ImmutableArray<Publication>> catalog = await CatalogFile.LoadAsync(Path.Combine(folder, "catalog.json"));
        return catalog switch
        {
            ImmutableArray<Publication> publications => new SavedDesk(folder, [.. publications.OfType<Book>()], members, finePolicy, clock, hours),
            Problem problem => problem,
        };
    }

    [GeneratedRegex(@"\s+")]
    private static partial Regex Spaces { get; }

    // First the journal, then the desk: what the reader has been told is always in the file.
    public string Run(string input)
    {
        string typed = Spaces.Replace(input, " ").Trim();
        Result<string> expanded = shorthand.Expand(typed);
        if (expanded is not string line)
        {
            return $"? {((Problem)expanded.Value!).Message}";
        }
        if (Commands.Parse(line) is Command command && MayChange(command))
        {
            if (command is DateCommand)
            {
                return "? the date comes from the clock";
            }
            DateTimeOffset now = clock.Now;                                   // read once, so that the day and the moment belong together
            DateOnly today = DateOnly.FromDateTime(now.DateTime);
            if (today > console.Today)                                        // a clock that was set back does not turn the desk back
            {
                RunAndWrite($"date {today:yyyy-MM-dd}", now, null);
            }
            return RunAndWrite(line, now, line == typed ? null : typed);
        }
        return console.Run(line);
    }

    public void Dispose() => journal.Dispose();

    private string RunAndWrite(string line, DateTimeOffset now, string? typed)
    {
        journal.Write(new JournalEntry(now, line, typed));
        return console.Run(line);
    }

    // A question changes nothing. Neither does a loan of an unknown book, but it would if the book were in the catalog at the next start.
    private bool MayChange(Command command) => command switch
    {
        WaitingCommand or HistoryCommand or HelpCommand => false,
        LendCommand(var isbn, var id) => books.ByKey.ContainsKey(isbn) && members.ContainsKey(id),
        ReturnCommand or OverdueCommand or DateCommand => true,
    };
}
