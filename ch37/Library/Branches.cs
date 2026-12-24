using System.Collections.Immutable;

namespace Library;

// A branch of the library, whose catalog is a list of lines read over a slow connection (simulated by a delay).
public sealed class Branch(string name, int milliseconds, bool online, params string[] lines)
{
    public string Name => name;

    // Occupies no thread while it waits. The task fails with an IOException or a FormatException.
    public async Task<ImmutableArray<Book>> ReadCatalogAsync()
    {
        await Task.Delay(milliseconds);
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
    // Reads all the catalogs at the same time. A branch that fails becomes a Problem; a bug fails the whole task.
    // onRead may be called on any thread, as soon as a branch has been read or has failed.
    public static async Task<UnionCatalog> ReadAllAsync(IReadOnlyList<Branch> branches, Action<Branch, bool>? onRead = null)
    {
        Result<ImmutableArray<Book>>[] readings = await Task.WhenAll(branches.Select(ReadOneAsync));

        var holdings =
            from pair in branches.Zip(readings)
            from book in pair.Second is ImmutableArray<Book> books ? books : []
            group pair.First.Name by book into copies
            orderby copies.Key.Title
            select new Holding(copies.Key, [.. copies]);
        return new UnionCatalog([.. holdings], [.. readings.Select(r => r.Value).OfType<Problem>()]);

        async Task<Result<ImmutableArray<Book>>> ReadOneAsync(Branch branch)
        {
            Result<ImmutableArray<Book>> result;
            try
            {
                result = await branch.ReadCatalogAsync();
            }
            catch (Exception e) when (e is IOException or FormatException)
            {
                result = new Problem(e.Message);
            }
            onRead?.Invoke(branch, result is ImmutableArray<Book>);      // outside the try block on purpose
            return result;
        }
    }

    // Asks every branch and answers as soon as one of them is known to have the book; null if none has it.
    public static async Task<Branch?> FirstWithAsync(IReadOnlyList<Branch> branches, string isbn)
    {
        await foreach (Task<Branch?> answer in Task.WhenEach(branches.Select(AskAsync)))
        {
            if (await answer is Branch found)
            {
                return found;                                 // the other questions go on, and nobody waits for them
            }
        }
        return null;

        async Task<Branch?> AskAsync(Branch branch)
        {
            try
            {
                return (await branch.ReadCatalogAsync()).Any(b => b.Isbn == isbn) ? branch : null;
            }
            catch (Exception e) when (e is IOException or FormatException)
            {
                return null;                                  // a branch that fails cannot lend the book
            }
        }
    }
}
