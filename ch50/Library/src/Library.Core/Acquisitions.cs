using System.Collections.Immutable;
using Microsoft.Extensions.Logging;

namespace Library;

// What a service knows about a book. Everything but the title can be missing.
public sealed record BookInfo(string Title, string? Author, int? Year, int? Pages);

public sealed record UnknownBook;

public sealed record NoAnswer(string Reason);

// Three different things, for which a caller has to do three different things.
public union Lookup(BookInfo, UnknownBook, NoAnswer);

// What the acquisitions need from the world. Other projects know how it is done.
public interface ITitleSource
{
    Task<Lookup> FindAsync(string isbn, CancellationToken token = default);
}

public interface ICatalogStorage
{
    Task<Result<ImmutableArray<Publication>>> LoadAsync(CancellationToken token = default);
    Task SaveAsync(IEnumerable<Publication> publications, CancellationToken token = default);
}

// Later: numbers for which there was no answer. They can be given to RunAsync again.
public sealed record AcquisitionReport(ImmutableArray<Book> Added, ImmutableArray<Problem> Problems, ImmutableArray<string> Later);

// New books whose numbers were scanned: asks for the titles, and adds the books to the catalog.
public sealed partial class Acquisitions(ICatalogStorage storage, ITitleSource titles, ILogger<Acquisitions> logger)
{
    public async Task<Result<AcquisitionReport>> RunAsync(IEnumerable<string> scanned, DateOnly today, CancellationToken token = default)
    {
        Result<ImmutableArray<Publication>> loaded = await storage.LoadAsync(token);
        if (loaded is not ImmutableArray<Publication> catalog)
        {
            var problem = (Problem)loaded.Value!;
            CatalogUnreadable(problem.Message);
            return problem;
        }
        HashSet<string> known = [.. catalog.OfType<Book>().Select(b => b.Isbn)];
        var added = ImmutableArray.CreateBuilder<Book>();
        var problems = ImmutableArray.CreateBuilder<Problem>();
        var later = ImmutableArray.CreateBuilder<string>();

        foreach (Result<string> number in scanned.Select(Isbn.Parse))
        {
            if (number is not string isbn)
            {
                problems.Add((Problem)number.Value!);
                continue;
            }
            if (!known.Add(isbn))
            {
                problems.Add(new Problem($"{isbn} is already there"));
                continue;
            }
            if (later.Count > 0)                                              // the service was asked several times. It is not asked for the others
            {
                later.Add(isbn);
                continue;
            }
            switch (await FindAsync(isbn))
            {
                case BookInfo { Year: int year } info:
                    added.Add(new Book(isbn, info.Title, info.Author ?? "unknown", year, info.Pages ?? 0) { Added = today });
                    BookFound(isbn, info.Title);
                    break;
                case BookInfo info:
                    problems.Add(new Problem($"{isbn} is {info.Title}, but the year is missing"));
                    break;
                case UnknownBook:
                    problems.Add(new Problem($"nobody knows {isbn}"));
                    break;
                case NoAnswer(var reason):
                    problems.Add(new Problem($"stopped at {isbn}: {reason}"));
                    later.Add(isbn);
                    ServiceSilent(isbn, reason);
                    break;
            }
        }
        if (added.Count > 0)
        {
            await storage.SaveAsync([.. catalog, .. added], CancellationToken.None);      // what was found is not thrown away
        }
        Finished(added.Count, problems.Count, later.Count);
        return new AcquisitionReport(added.ToImmutable(), problems.ToImmutable(), later.ToImmutable());

        async Task<Lookup> FindAsync(string isbn)
        {
            try
            {
                return await titles.FindAsync(isbn, token);
            }
            catch (OperationCanceledException)
            {
                return new NoAnswer("somebody has ended the search");
            }
        }
    }

    [LoggerMessage(EventId = 101, Level = LogLevel.Debug, Message = "{Isbn} is {Title}")]
    private partial void BookFound(string isbn, string title);

    [LoggerMessage(EventId = 102, Level = LogLevel.Information, Message = "Acquisitions: {Added} added, {Problems} problems, {Later} for later")]
    private partial void Finished(int added, int problems, int later);

    [LoggerMessage(EventId = 103, Level = LogLevel.Warning, Message = "The service was silent at {Isbn}: {Reason}")]
    private partial void ServiceSilent(string isbn, string reason);

    [LoggerMessage(EventId = 104, Level = LogLevel.Error, Message = "The catalog cannot be read: {Reason}")]
    private partial void CatalogUnreadable(string reason);
}
