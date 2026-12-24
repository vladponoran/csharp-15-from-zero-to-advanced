using System.Collections.Immutable;

namespace Library;

// Later: numbers for which there was no answer. They can be given to RunAsync again.
public sealed record AcquisitionReport(ImmutableArray<Book> Added, ImmutableArray<Problem> Problems, ImmutableArray<string> Later);

// New books whose numbers were scanned: asks for the titles, and adds the books to the catalog file.
public static class Acquisitions
{
    public static async Task<Result<AcquisitionReport>> RunAsync(
        IEnumerable<string> scanned, string catalogPath, TitleService service, DateOnly today, CancellationToken token = default)
    {
        Result<ImmutableArray<Publication>> loaded = await CatalogFile.LoadAsync(catalogPath, token);
        if (loaded is not ImmutableArray<Publication> catalog)
        {
            return (Problem)loaded.Value!;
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
                    break;
            }
        }
        if (added.Count > 0)
        {
            await CatalogFile.SaveAsync(catalogPath, [.. catalog, .. added], CancellationToken.None);      // what was found is not thrown away
        }
        return new AcquisitionReport(added.ToImmutable(), problems.ToImmutable(), later.ToImmutable());

        async Task<Lookup> FindAsync(string isbn)
        {
            try
            {
                return await service.FindAsync(isbn, token);
            }
            catch (OperationCanceledException)
            {
                return new NoAnswer("somebody has ended the search");
            }
        }
    }
}
