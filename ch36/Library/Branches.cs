using System.Collections.Immutable;

namespace Library;

// A branch of the library, whose catalog is a list of lines read over a slow connection (simulated by a wait).
public sealed class Branch(string name, int milliseconds, bool online, params string[] lines)
{
    public string Name => name;

    // Blocks the thread that calls it, and may throw: the caller decides on which thread that happens.
    public ImmutableArray<Book> ReadCatalog()
    {
        Thread.Sleep(milliseconds);
        if (!online)
        {
            throw new IOException($"{name} does not answer");
        }
        return [.. lines.Select(ParseBook)];
    }

    private Book ParseBook(string line) => line.Split(';') switch
    {
        [var isbn, var title, var author, var y, var p] when int.TryParse(y, out int year) && int.TryParse(p, out int pages)
            => new Book(isbn, title, author, year, pages),
        _ => throw new FormatException($"{name} sent a line that is not a book: '{line}'"),
    };
}

// One title, and the branches that have it.
public sealed record Holding(Book Book, ImmutableArray<string> Branches);

public sealed record UnionCatalog(ImmutableArray<Holding> Holdings, ImmutableArray<Problem> Problems);

public static class BranchNetwork
{
    // Reads all the catalogs at the same time: one task per branch, each with a result of its own.
    // onRead is called on a pool thread, as soon as a branch has been read or has failed.
    public static UnionCatalog ReadAll(IReadOnlyList<Branch> branches, Action<Branch, bool>? onRead = null)
    {
        Task<ImmutableArray<Book>>[] reads = [.. branches.Select(b => Task.Run(b.ReadCatalog))];
        Task[] notices = [.. reads.Zip(branches, (read, branch) =>
            read.ContinueWith(t => onRead?.Invoke(branch, t.IsCompletedSuccessfully)))];

        var problems = ImmutableArray.CreateBuilder<Problem>();
        try
        {
            Task.WaitAll([.. reads, .. notices]);
        }
        catch (AggregateException e)
        {
            e.Handle(x =>                                    // on this thread, one exception after another
            {
                if (x is not (IOException or FormatException))
                {
                    return false;                            // a bug, not a problem of a branch
                }
                problems.Add(new Problem(x.Message));
                return true;
            });
        }

        // Every task has ended, so Result neither waits nor throws here.
        var holdings =
            from pair in branches.Zip(reads)
            where pair.Second.IsCompletedSuccessfully
            from book in pair.Second.Result
            group pair.First.Name by book into copies
            orderby copies.Key.Title
            select new Holding(copies.Key, [.. copies]);
        return new UnionCatalog([.. holdings], problems.ToImmutable());
    }
}
