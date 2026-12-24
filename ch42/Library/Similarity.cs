namespace Library;

// "Readers of this book may also like...": compares every book with every other one.
public static class Similarity
{
    // The index of the most similar book for each book, -1 if there is no other. Uses all the processors.
    // The list must not change in the meantime.
    public static int[] Closest(IReadOnlyList<Book> books, CancellationToken token = default)
    {
        var closest = new int[books.Count];
        Parallel.For(0, books.Count, new ParallelOptions { CancellationToken = token }, i =>
        {
            closest[i] = ClosestTo(books, i);                                 // each round writes only its own slot
        });
        return closest;
    }

    // A pure function: it reads the books and changes nothing.
    public static int ClosestTo(IReadOnlyList<Book> books, int index)
    {
        int best = -1, bestDistance = int.MaxValue;
        for (int i = 0; i < books.Count; i++)
        {
            int distance = i == index ? int.MaxValue : Distance(books[index], books[i]);
            if (distance < bestDistance)
            {
                (best, bestDistance) = (i, distance);
            }
        }
        return best;
    }

    private static int Distance(Book a, Book b) =>
        Math.Abs(a.Year - b.Year) * 2
        + Math.Abs(a.Pages - b.Pages) / 10
        + (string.Equals(a.Author, b.Author, StringComparison.OrdinalIgnoreCase) ? 0 : 50);
}
