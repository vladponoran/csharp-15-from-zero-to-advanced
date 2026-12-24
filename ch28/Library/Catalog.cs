using System.Collections.Immutable;

namespace Library;

public static class Catalog
{
    extension(IEnumerable<Book> books)
    {
        public IEnumerable<Book> ByAuthor(string author)
        {
            foreach (Book book in books)
            {
                if (string.Equals(book.Author, author, StringComparison.OrdinalIgnoreCase))
                {
                    yield return book;
                }
            }
        }
    }

    extension<T>(IEnumerable<T> items) where T : Publication
    {
        public IEnumerable<T> PublishedBetween(int from, int to)
        {
            foreach (T item in items)
            {
                if (item.Year >= from && item.Year <= to)
                {
                    yield return item;
                }
            }
        }

        public IEnumerable<string> Titles()
        {
            foreach (T item in items)
            {
                yield return item.Title;
            }
        }
    }

    extension<T>(IEnumerable<T> source)
    {
        public IEnumerable<T> TakeFirst(int count)
        {
            if (count <= 0)
            {
                yield break;
            }
            foreach (T item in source)
            {
                yield return item;
                if (--count == 0)
                {
                    yield break;
                }
            }
        }

        // Splits a sequence into pages of at most size elements, one page at a time.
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
                        yield return page.DrainToImmutable();   // hands over the page, empties the builder
                    }
                }
                if (page.Count > 0)
                {
                    yield return page.DrainToImmutable();       // the last, shorter page
                }
            }
        }
    }
}
