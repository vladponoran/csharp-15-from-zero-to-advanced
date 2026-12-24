using System.Collections.Immutable;

namespace Library;

public static class Catalog
{
    extension<T>(IEnumerable<T> source)
    {
        // The two general stages: the caller says what to keep and what to make of each item.
        public IEnumerable<T> Matching(Func<T, bool> keep)
        {
            ArgumentNullException.ThrowIfNull(keep);
            return Iterate(source, keep);

            static IEnumerable<T> Iterate(IEnumerable<T> source, Func<T, bool> keep)
            {
                foreach (T item in source)
                {
                    if (keep(item))
                    {
                        yield return item;
                    }
                }
            }
        }

        public IEnumerable<TResult> Map<TResult>(Func<T, TResult> transform)
        {
            ArgumentNullException.ThrowIfNull(transform);
            return Iterate(source, transform);

            static IEnumerable<TResult> Iterate(IEnumerable<T> source, Func<T, TResult> transform)
            {
                foreach (T item in source)
                {
                    yield return transform(item);
                }
            }
        }

        // A buffering stage: it must read everything before it can hand out the first item.
        public List<T> SortedBy(Comparison<T> comparison)
        {
            List<T> items = [.. source];
            items.Sort(comparison);
            return items;
        }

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

    // The specific searches of section 28.5 are now one line each, built on Matching and Map.
    extension(IEnumerable<Book> books)
    {
        public IEnumerable<Book> ByAuthor(string author) =>
            books.Matching(b => string.Equals(b.Author, author, StringComparison.OrdinalIgnoreCase));
    }

    extension<T>(IEnumerable<T> items) where T : Publication
    {
        public IEnumerable<T> PublishedBetween(int from, int to) =>
            items.Matching(p => p.Year >= from && p.Year <= to);

        public IEnumerable<string> Titles() => items.Map(static p => p.Title);
    }
}
