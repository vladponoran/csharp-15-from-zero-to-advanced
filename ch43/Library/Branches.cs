using System.Collections.Immutable;
using System.Runtime.CompilerServices;

namespace Library;

// A branch of the library, whose catalog is a list of lines read over a slow connection (simulated by a delay).
public sealed class Branch(string name, int milliseconds, bool online, params string[] lines)
{
    public string Name => name;

    // Occupies no thread while it waits, and stops waiting when asked to.
    // The task fails with an IOException or a FormatException.
    public async Task<ImmutableArray<Book>> ReadCatalogAsync(CancellationToken token = default)
    {
        await Task.Delay(milliseconds, token);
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

// What one branch has answered: its books, or the reason why there are none.
public sealed record BranchReading(Branch Branch, Result<ImmutableArray<Book>> Result);

public static class BranchNetwork
{
    // Asks all the branches at the same time and yields each answer as soon as it is known.
    // A branch that fails, or needs longer than the limit, becomes a Problem. Leaving the loop early stops the others.
    public static async IAsyncEnumerable<BranchReading> ReadEachAsync(
        IReadOnlyList<Branch> branches, TimeSpan limit, [EnumeratorCancellation] CancellationToken token = default)
    {
        using var stop = CancellationTokenSource.CreateLinkedTokenSource(token);
        Task<BranchReading>[] readings = [.. branches.Select(branch => ReadOneAsync(branch, limit, stop.Token))];
        try
        {
            await foreach (Task<BranchReading> reading in Task.WhenEach(readings))
            {
                yield return await reading;
            }
        }
        finally
        {
            stop.Cancel();                                                  // has no effect if all have ended
            Task all = Task.WhenAll(readings);
            await all.ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
        }
    }

    private static async Task<BranchReading> ReadOneAsync(Branch branch, TimeSpan limit, CancellationToken token)
    {
        using var clock = CancellationTokenSource.CreateLinkedTokenSource(token);
        clock.CancelAfter(limit);
        try
        {
            return new(branch, await branch.ReadCatalogAsync(clock.Token));
        }
        catch (Exception e) when (e is IOException or FormatException)
        {
            return new(branch, new Problem(e.Message));
        }
        catch (OperationCanceledException) when (!token.IsCancellationRequested)
        {
            return new(branch, new Problem($"{branch.Name} did not answer within {limit.TotalMilliseconds} ms"));
        }
    }

    // One catalog of all the branches. Reports come one at a time, in the order in which the branches answer.
    public static async Task<UnionCatalog> ReadAllAsync(
        IReadOnlyList<Branch> branches, TimeSpan limit, IProgress<BranchReading>? progress = null, CancellationToken token = default)
    {
        var results = new Dictionary<Branch, Result<ImmutableArray<Book>>>();
        await foreach (BranchReading reading in ReadEachAsync(branches, limit, token))
        {
            results.Add(reading.Branch, reading.Result);
            progress?.Report(reading);
        }

        var holdings =
            from branch in branches                                         // the order of the list, not of the answers
            from book in results[branch] is ImmutableArray<Book> books ? books : []
            group branch.Name by book into copies
            orderby copies.Key.Title
            select new Holding(copies.Key, [.. copies]);
        return new UnionCatalog([.. holdings], [.. branches.Select(branch => results[branch].Value).OfType<Problem>()]);
    }

    // The first branch that is known to have the book; null if none has it.
    public static async Task<Branch?> FirstWithAsync(
        IReadOnlyList<Branch> branches, string isbn, TimeSpan limit, CancellationToken token = default)
    {
        await foreach (var (branch, result) in ReadEachAsync(branches, limit, token))
        {
            if (result is ImmutableArray<Book> books && books.Any(b => b.Isbn == isbn))
            {
                return branch;                                              // ends the iterator, and with it the other questions
            }
        }
        return null;
    }
}
