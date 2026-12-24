using System.Collections.Immutable;

namespace Library;

// One line of a supplier's list, and what it says: a book whose number of pages is not known yet.
public sealed record ListLine(int Number, string Text);

public sealed record Draft(int Number, string Isbn, string Title, string Author, int Year);

public sealed record ImportReport(int Added, int Batches, ImmutableArray<Problem> Problems);

// Reads a supplier's list, asks for the number of pages of each book, and adds the books to the catalog in batches.
// A bad line or an unknown book is a Problem, and the import goes on. Any other exception, or a request to stop, ends it.
public static class Import
{
    public static async Task<ImportReport> RunAsync(
        IAsyncEnumerable<string> list, Func<string, CancellationToken, Task<int>> pagesOf, SharedDesk desk,
        int workers = 8, int batchSize = 25, IProgress<int>? added = null, CancellationToken token = default)
    {
        var problems = new List<(int Number, Problem Problem)>();             // used only by the last stage
        int count = 0, batches = 0;

        var pipeline = new Pipeline(capacity: 2 * workers, token);
        var lines = pipeline.From(list.Select((text, index) => new ListLine(index + 1, text)));
        var drafts = pipeline.Stage(lines, 1, (line, _) => Task.FromResult((line.Number, Draft: Read(line))));
        var books = pipeline.Stage(drafts, workers, async (item, token) => (item.Number, Book: await CompleteAsync(item.Draft, pagesOf, token)));
        await pipeline.RunAsync(pipeline.Batch(books, batchSize), batch =>
        {
            var good = new List<Book>(batch.Count);
            foreach (var (number, result) in batch)
            {
                switch (result)
                {
                    case Book book:
                        good.Add(book);
                        break;
                    case Problem problem:
                        problems.Add((number, problem));
                        break;
                }
            }
            ImmutableArray<Problem> refused = desk.AddRange(good);            // one lock for the whole batch
            problems.AddRange(refused.Select(problem => (int.MaxValue, problem)));
            count += good.Count - refused.Length;
            batches++;
            added?.Report(count);
        });
        return new(count, batches, [.. problems.OrderBy(p => p.Number).Select(p => p.Problem)]);
    }

    // A pure function: easy to test, and it knows nothing about channels.
    public static Result<Draft> Read(ListLine line) => Fields.Split(line.Text) switch
    {
        ImmutableArray<string> fields => Read(line.Number, fields),
        Problem(var message) => new Problem($"line {line.Number}: {message}"),
    };

    private static Result<Draft> Read(int number, ImmutableArray<string> fields) => fields switch
    {
        ["", ..] => new Problem($"line {number}: the ISBN is missing"),
        [var isbn, var title, var author, var y] => (Isbn.Parse(isbn), int.TryParse(y, out int year)) switch
        {
            (string key, true) => new Draft(number, key, title, author, year),
            (Problem(var message), _) => new Problem($"line {number}: {message}"),
            _ => new Problem($"line {number}: '{y}' is not a year"),
        },
        _ => new Problem($"line {number}: {fields.Length} fields instead of 4"),
    };

    private static async Task<Result<Book>> CompleteAsync(
        Result<Draft> result, Func<string, CancellationToken, Task<int>> pagesOf, CancellationToken token)
    {
        if (result is not Draft draft)
        {
            return (Problem)result.Value!;
        }
        try
        {
            return new Book(draft.Isbn, draft.Title, draft.Author, draft.Year, await pagesOf(draft.Isbn, token));
        }
        catch (KeyNotFoundException)
        {
            return new Problem($"line {draft.Number}: nobody knows the number of pages of {draft.Title}");
        }
    }
}
