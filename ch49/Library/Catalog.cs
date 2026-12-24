namespace Library;

public static class Catalog
{
    // InPages is gone too: LINQ's Chunk splits a sequence into pages.
    extension(IEnumerable<Book> books)
    {
        public IEnumerable<Book> ByAuthor(string author) =>
            books.Where(b => string.Equals(b.Author, author, StringComparison.OrdinalIgnoreCase));

        // The order of the shelves: author, then year, then title; OrderBy is stable, so equal books keep their order.
        public IOrderedEnumerable<Book> InShelfOrder() =>
            books.OrderBy(b => b.Author, StringComparer.OrdinalIgnoreCase)
                 .ThenBy(b => b.Year)
                 .ThenBy(b => b.Title, StringComparer.Ordinal);

        // The one book with this title, null if there is none; two books with the same title are an error.
        public Book? WithTitle(string title) =>
            books.SingleOrDefault(b => string.Equals(b.Title, title, StringComparison.OrdinalIgnoreCase));
    }

    extension<T>(IEnumerable<T> items) where T : Publication
    {
        public IEnumerable<T> PublishedBetween(int from, int to) =>
            items.Where(p => p.Year >= from && p.Year <= to);

        public IEnumerable<string> Titles() => items.Select(static p => p.Title);
    }
}
