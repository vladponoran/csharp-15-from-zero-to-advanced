using System.Collections.Immutable;

namespace Library;

// A desk whose loans survive the end of the program. The books come from the catalog file, and the loans are not stored at all:
// they are the result of all the commands in the journal, carried out again when the desk is opened.
public sealed class SavedDesk : IDisposable
{
    private readonly KeyedStore<string, Book> books = new();
    private readonly ImmutableArray<Member> members;
    private readonly DeskConsole console;
    private readonly Journal journal;

    private SavedDesk(string folder, ImmutableArray<Book> catalog, ImmutableArray<Member> members, Func<int, Money> finePolicy)
    {
        this.members = members;
        foreach (Book book in catalog)
        {
            books.Add(book);
        }
        Desk = new LendingDesk(books, [], finePolicy);
        console = new DeskConsole(Desk, members, DateOnly.MinValue);
        journal = new Journal(Path.Combine(folder, "journal.txt"));
        var skipped = ImmutableArray.CreateBuilder<string>();
        foreach (string line in journal.Earlier)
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

    public int Replayed => journal.Earlier.Length - Skipped.Length;

    // Commands that no longer make sense, because a book or a member has disappeared since.
    public ImmutableArray<string> Skipped { get; }

    public static async Task<Result<SavedDesk>> OpenAsync(string folder, ImmutableArray<Member> members, Func<int, Money> finePolicy)
    {
        Result<ImmutableArray<Publication>> catalog = await CatalogFile.LoadAsync(Path.Combine(folder, "catalog.json"));
        return catalog switch
        {
            ImmutableArray<Publication> publications => new SavedDesk(folder, [.. publications.OfType<Book>()], members, finePolicy),
            Problem problem => problem,
        };
    }

    // First the journal, then the desk: what the reader has been told is always in the file.
    public string Run(string line)
    {
        if (Commands.Parse(line) is Command command && MayChange(command))
        {
            if (console.Today == DateOnly.MinValue && command is not DateCommand)
            {
                return "? the desk needs a date first: date <yyyy-MM-dd>";
            }
            journal.Write(line);
        }
        return console.Run(line);
    }

    public void Dispose() => journal.Dispose();

    // A question changes nothing. Neither does a loan of an unknown book, but it would if the book were in the catalog at the next start.
    private bool MayChange(Command command) => command switch
    {
        WaitingCommand or HistoryCommand => false,
        LendCommand(var isbn, var id) => books.ByKey.ContainsKey(isbn) && members.Any(m => m.Id == id),
        ReturnCommand or OverdueCommand or DateCommand => true,
    };
}
