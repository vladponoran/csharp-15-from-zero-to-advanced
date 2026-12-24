using System.Collections.Immutable;

namespace Library;

public static class Catalog
{
    // Matching, Map, TakeFirst and SortedBy are gone: LINQ's Where, Select, Take and OrderBy replace them.
    extension<T>(IEnumerable<T> source)
    {
        public IEnumerable<ImmutableArray<T>> InPages(int size)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size);
            return Paginate(source, size);

            static IEnumerable<ImmutableArray<T>> Paginate(IEnumerable<T> source, int size)
            {
                var page = ImmutableArray.CreateBuilder<T>(size);
                foreach (T item in source)
                {
                    page.Add(item);
                    if (page.Count == size)
                    {
                        yield return page.DrainToImmutable();
                    }
                }
                if (page.Count > 0)
                {
                    yield return page.DrainToImmutable();
                }
            }
        }
    }

    extension(IEnumerable<Book> books)
    {
        public IEnumerable<Book> ByAuthor(string author) =>
            books.Where(b => string.Equals(b.Author, author, StringComparison.OrdinalIgnoreCase));

        // The order of the shelves: author, then year, then title; OrderBy is stable, so equal books keep their order.
        public IOrderedEnumerable<Book> InShelfOrder() =>
            books.OrderBy(b => b.Author, StringComparer.OrdinalIgnoreCase)
                 .ThenBy(b => b.Year)
                 .ThenBy(b => b.Title, StringComparer.Ordinal);
    }

    extension<T>(IEnumerable<T> items) where T : Publication
    {
        public IEnumerable<T> PublishedBetween(int from, int to) =>
            items.Where(p => p.Year >= from && p.Year <= to);

        public IEnumerable<string> Titles() => items.Select(static p => p.Title);
    }
}
